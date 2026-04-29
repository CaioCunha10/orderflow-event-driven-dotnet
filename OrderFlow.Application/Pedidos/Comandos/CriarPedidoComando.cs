using MediatR;
using MassTransit;
using OrderFlow.Application.DTOs;
using OrderFlow.Application.Interfaces;
using OrderFlow.Domain.Entidades;
using OrderFlow.Domain.Eventos;
using OrderFlow.Domain.Excecoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace OrderFlow.Application.Pedidos.Comandos;

public record CriarPedidoComando(string EmailCliente, List<ItemPedidoRequest> Itens) : IRequest<PedidoResponse>;

public class CriarPedidoComandoHandler : IRequestHandler<CriarPedidoComando, PedidoResponse>
{
    private readonly IPedidoRepositorio _pedidoRepositorio;
    private readonly IProdutoRepositorio _produtoRepositorio;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<CriarPedidoComandoHandler> _logger;
    private readonly IServicoCache _cache;

    public CriarPedidoComandoHandler(
        IPedidoRepositorio pedidoRepositorio, 
        IProdutoRepositorio produtoRepositorio, 
        IPublishEndpoint publishEndpoint,
        ILogger<CriarPedidoComandoHandler> logger,
        IServicoCache cache)
    {
        _pedidoRepositorio = pedidoRepositorio;
        _produtoRepositorio = produtoRepositorio;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
        _cache = cache;
    }

    public async Task<PedidoResponse> Handle(CriarPedidoComando request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando criação de pedido para {Email}", request.EmailCliente);

        var pedido = new Pedido(request.EmailCliente);
        var idsProdutos = request.Itens.Select(x => x.ProdutoId).ToList();
        var produtos = await _produtoRepositorio.ObterVariosPorIdsAsync(idsProdutos);

        try 
        {
            foreach (var itemRequest in request.Itens)
            {
                var produto = produtos.FirstOrDefault(p => p.Id == itemRequest.ProdutoId) 
                    ?? throw new ExcecaoDominio($"Produto {itemRequest.ProdutoId} não encontrado.");

                produto.ReduzirEstoque(itemRequest.Quantidade);
                
                pedido.AdicionarItem(produto.Id, produto.Nome, produto.Preco, itemRequest.Quantidade);
                
                await _produtoRepositorio.AtualizarAsync(produto);
            }

            await _pedidoRepositorio.AdicionarAsync(pedido);

            await _cache.RemoverAsync("todos_pedidos");

            _logger.LogInformation("Pedido {PedidoId} criado com sucesso. Publicando evento...", pedido.Id);

            await _publishEndpoint.Publish(new PedidoCriadoEvento(pedido.Id, pedido.EmailCliente, pedido.ValorTotal), cancellationToken);

            return MapearParaResponse(pedido);
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogError("Conflito de concorrência ao criar pedido para {Email}. Estoque alterado por outro usuário.", request.EmailCliente);
            throw new ExcecaoDominio("Este item acabou de ser comprado por outro usuário. Por favor, tente novamente.");
        }
        catch (Exception ex) when (ex is not ExcecaoDominio)
        {
            _logger.LogError(ex, "Erro inesperado ao criar pedido.");
            throw;
        }
    }

    private static PedidoResponse MapearParaResponse(Pedido pedido)
    {
        return new PedidoResponse(
            pedido.Id,
            pedido.EmailCliente,
            pedido.Status.ToString(),
            pedido.ValorTotal,
            pedido.CriadoEm,
            pedido.Itens.Select(i => new ItemPedidoResponse(i.Id, i.ProdutoId, i.ProdutoNome, i.PrecoUnitario, i.Quantidade, i.Total)).ToList()
        );
    }
}

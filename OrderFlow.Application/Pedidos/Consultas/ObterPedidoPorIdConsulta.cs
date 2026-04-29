using MediatR;
using OrderFlow.Application.DTOs;
using OrderFlow.Application.Interfaces;

namespace OrderFlow.Application.Pedidos.Consultas;

public record ObterPedidoPorIdConsulta(Guid Id) : IRequest<PedidoResponse?>;

public class ObterPedidoPorIdConsultaHandler : IRequestHandler<ObterPedidoPorIdConsulta, PedidoResponse?>
{
    private readonly IPedidoRepositorio _repositorio;
    private readonly IServicoCache _cache;

    public ObterPedidoPorIdConsultaHandler(IPedidoRepositorio repositorio, IServicoCache cache)
    {
        _repositorio = repositorio;
        _cache = cache;
    }

    public async Task<PedidoResponse?> Handle(ObterPedidoPorIdConsulta request, CancellationToken cancellationToken)
    {
        string chaveCache = $"pedido_{request.Id}";

        // Estratégia Cache Aside
        var pedidoCacheado = await _cache.ObterAsync<PedidoResponse>(chaveCache);
        if (pedidoCacheado != null) return pedidoCacheado;

        var pedido = await _repositorio.ObterPorIdAsync(request.Id);
        if (pedido == null) return null;

        var response = new PedidoResponse(
            pedido.Id,
            pedido.EmailCliente,
            pedido.Status.ToString(),
            pedido.ValorTotal,
            pedido.CriadoEm,
            pedido.Itens.Select(i => new ItemPedidoResponse(i.Id, i.ProdutoId, i.ProdutoNome, i.PrecoUnitario, i.Quantidade, i.Total)).ToList()
        );

        await _cache.DefinirAsync(chaveCache, response, TimeSpan.FromMinutes(10));

        return response;
    }
}

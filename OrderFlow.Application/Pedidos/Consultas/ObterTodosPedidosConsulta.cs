using MediatR;
using OrderFlow.Application.DTOs;
using OrderFlow.Application.Interfaces;

namespace OrderFlow.Application.Pedidos.Consultas;

public record ObterTodosPedidosConsulta() : IRequest<List<PedidoResponse>>;

public class ObterTodosPedidosConsultaHandler : IRequestHandler<ObterTodosPedidosConsulta, List<PedidoResponse>>
{
    private readonly IPedidoRepositorio _repositorio;
    private readonly IServicoCache _cache;

    public ObterTodosPedidosConsultaHandler(IPedidoRepositorio repositorio, IServicoCache cache)
    {
        _repositorio = repositorio;
        _cache = cache;
    }

    public async Task<List<PedidoResponse>> Handle(ObterTodosPedidosConsulta request, CancellationToken cancellationToken)
    {
        string chaveCache = "todos_pedidos";

        var pedidosCacheados = await _cache.ObterAsync<List<PedidoResponse>>(chaveCache);
        if (pedidosCacheados != null) return pedidosCacheados;

        var pedidos = await _repositorio.ObterTodosAsync();
        
        var response = pedidos.Select(pedido => new PedidoResponse(
            pedido.Id,
            pedido.EmailCliente,
            pedido.Status.ToString(),
            pedido.ValorTotal,
            pedido.CriadoEm,
            pedido.Itens.Select(i => new ItemPedidoResponse(i.Id, i.ProdutoId, i.ProdutoNome, i.PrecoUnitario, i.Quantidade, i.Total)).ToList()
        )).ToList();

        await _cache.DefinirAsync(chaveCache, response, TimeSpan.FromMinutes(5));

        return response;
    }
}

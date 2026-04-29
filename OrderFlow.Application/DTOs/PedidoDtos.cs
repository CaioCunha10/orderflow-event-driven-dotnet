namespace OrderFlow.Application.DTOs;

public record ItemPedidoRequest(Guid ProdutoId, int Quantidade);
public record CriarPedidoRequest(string EmailCliente, List<ItemPedidoRequest> Itens);

public record ItemPedidoResponse(Guid Id, Guid ProdutoId, string ProdutoNome, decimal PrecoUnitario, int Quantidade, decimal Total);
public record PedidoResponse(Guid Id, string EmailCliente, string Status, decimal ValorTotal, DateTime CriadoEm, List<ItemPedidoResponse> Itens);

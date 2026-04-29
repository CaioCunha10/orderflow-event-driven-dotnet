namespace OrderFlow.Domain.Eventos;

public record PedidoCriadoEvento(Guid PedidoId, string EmailCliente, decimal ValorTotal);
public record PedidoPagoEvento(Guid PedidoId);
public record PedidoEnviadoEvento(Guid PedidoId);
public record PedidoEntregueEvento(Guid PedidoId);
public record ErroConcorrenciaEvento(Guid ProdutoId, string Mensagem);

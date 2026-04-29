using MassTransit;
using OrderFlow.Application.Interfaces;
using OrderFlow.Domain.Eventos;
using Microsoft.Extensions.Logging;

namespace OrderFlow.Worker.Consumidores;

public class PedidoPagoConsumidor : IConsumer<PedidoPagoEvento>
{
    private readonly IPedidoRepositorio _repositorio;
    private readonly ILogger<PedidoPagoConsumidor> _logger;

    public PedidoPagoConsumidor(IPedidoRepositorio repositorio, ILogger<PedidoPagoConsumidor> logger)
    {
        _repositorio = repositorio;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PedidoPagoEvento> context)
    {
        var mensagem = context.Message;
        _logger.LogInformation("[Pedido: {PedidoId}] Evento recebido: PedidoPago", mensagem.PedidoId);

        var pedido = await _repositorio.ObterPorIdAsync(mensagem.PedidoId);
        if (pedido == null) return;

        _logger.LogInformation("[Pedido: {PedidoId}] Iniciando logística de envio...", mensagem.PedidoId);
        
        await Task.Delay(2000);
        pedido.MarcarComoEnviado();
        await _repositorio.AtualizarAsync(pedido);
        _logger.LogInformation("[Pedido: {PedidoId}] Pedido ENVIADO para transportadora.", mensagem.PedidoId);

        await Task.Delay(3000);
        pedido.MarcarComoEntregue();
        await _repositorio.AtualizarAsync(pedido);
        _logger.LogInformation("[Pedido: {PedidoId}] Pedido ENTREGUE com sucesso ao cliente.", mensagem.PedidoId);
    }
}

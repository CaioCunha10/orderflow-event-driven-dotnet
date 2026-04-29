using MassTransit;
using OrderFlow.Application.Interfaces;
using OrderFlow.Domain.Eventos;
using Microsoft.Extensions.Logging;

namespace OrderFlow.Worker.Consumidores;

public class PedidoCriadoConsumidor : IConsumer<PedidoCriadoEvento>
{
    private readonly IPedidoRepositorio _repositorio;
    private readonly IServicoIdempotencia _idempotencia;
    private readonly ILogger<PedidoCriadoConsumidor> _logger;

    public PedidoCriadoConsumidor(IPedidoRepositorio repositorio, IServicoIdempotencia idempotencia, ILogger<PedidoCriadoConsumidor> logger)
    {
        _repositorio = repositorio;
        _idempotencia = idempotencia;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PedidoCriadoEvento> context)
    {
        var mensagem = context.Message;
        var eventoId = context.MessageId ?? Guid.NewGuid();
        var nomeConsumidor = nameof(PedidoCriadoConsumidor);

        _logger.LogInformation("[Pedido: {PedidoId}] Evento recebido: PedidoCriado", mensagem.PedidoId);

        if (await _idempotencia.JaFoiProcessadoAsync(eventoId, nomeConsumidor))
        {
            _logger.LogWarning("[Pedido: {PedidoId}] Idempotência: Evento já processado anteriormente. Ignorando...", mensagem.PedidoId);
            return;
        }

        if (mensagem.EmailCliente.Equals("falha@retry.com", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogError("[Pedido: {PedidoId}] Falha simulada no pagamento (Tentativa: {RetryCount})", 
                mensagem.PedidoId, context.GetRetryCount() + 1);
            
            throw new Exception("Gateway de pagamento indisponível temporariamente.");
        }

        _logger.LogInformation("[Pedido: {PedidoId}] Processando pagamento (Valor: R$ {Total})...", mensagem.PedidoId, mensagem.ValorTotal);
        
        await Task.Delay(2000);

        var pedido = await _repositorio.ObterPorIdAsync(mensagem.PedidoId);
        if (pedido != null)
        {
            pedido.MarcarComoProcessando();
            pedido.MarcarComoPago();
            await _repositorio.AtualizarAsync(pedido);

            await _idempotencia.MarcarComoProcessadoAsync(eventoId, nomeConsumidor);

            _logger.LogInformation("[Pedido: {PedidoId}] Pagamento APROVADO. Publicando evento de envio...", mensagem.PedidoId);
            
            await context.Publish(new PedidoPagoEvento(pedido.Id));
        }
    }
}

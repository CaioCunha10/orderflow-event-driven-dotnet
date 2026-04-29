namespace OrderFlow.Domain.Entidades;

public class EventoProcessado
{
    public Guid EventoId { get; private set; }
    public string NomeConsumidor { get; private set; } = string.Empty;
    public DateTime ProcessadoEm { get; private set; }

    private EventoProcessado() { }

    public EventoProcessado(Guid eventoId, string nomeConsumidor)
    {
        EventoId = eventoId;
        NomeConsumidor = nomeConsumidor;
        ProcessadoEm = DateTime.UtcNow;
    }
}

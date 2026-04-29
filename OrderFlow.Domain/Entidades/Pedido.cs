using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Excecoes;

namespace OrderFlow.Domain.Entidades;

public class Pedido
{
    private readonly List<ItemPedido> _itens = new();

    public Guid Id { get; private set; }
    public string EmailCliente { get; private set; } = string.Empty;
    public DateTime CriadoEm { get; private set; }
    public StatusPedido Status { get; private set; }
    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();
    public decimal ValorTotal => _itens.Sum(x => x.Total);

    private Pedido() { }

    public Pedido(string emailCliente)
    {
        if (string.IsNullOrWhiteSpace(emailCliente))
            throw new ExcecaoDominio("O e-mail do cliente é obrigatório.");

        Id = Guid.NewGuid();
        EmailCliente = emailCliente;
        CriadoEm = DateTime.UtcNow;
        Status = StatusPedido.Criado;
    }

    public void AdicionarItem(Guid produtoId, string produtoNome, decimal precoUnitario, int quantidade)
    {
        if (Status != StatusPedido.Criado)
            throw new ExcecaoDominio("Não é possível adicionar itens a um pedido que já está em processamento.");

        if (quantidade <= 0)
            throw new ExcecaoDominio("A quantidade deve ser maior que zero.");

        if (precoUnitario <= 0)
            throw new ExcecaoDominio("O preço unitário deve ser maior que zero.");

        _itens.Add(new ItemPedido(produtoId, produtoNome, precoUnitario, quantidade));
    }

    public void MarcarComoProcessando()
    {
        if (Status != StatusPedido.Criado)
            throw new ExcecaoDominio($"Não é possível processar um pedido com status {Status}.");
        
        if (!_itens.Any())
            throw new ExcecaoDominio("Não é possível processar um pedido sem itens.");

        Status = StatusPedido.Processando;
    }

    public void MarcarComoPago()
    {
        if (Status != StatusPedido.Processando)
            throw new ExcecaoDominio("O pedido deve estar em processamento para ser marcado como pago.");

        Status = StatusPedido.Pago;
    }

    public void MarcarComoEnviado()
    {
        if (Status != StatusPedido.Pago)
            throw new ExcecaoDominio("O pedido deve estar pago antes de ser enviado.");

        Status = StatusPedido.Enviado;
    }

    public void MarcarComoEntregue()
    {
        if (Status != StatusPedido.Enviado)
            throw new ExcecaoDominio("O pedido deve ter sido enviado antes de ser marcado como entregue.");

        Status = StatusPedido.Entregue;
    }

    public void Cancelar()
    {
        if (Status == StatusPedido.Enviado || Status == StatusPedido.Entregue)
            throw new ExcecaoDominio("Não é possível cancelar um pedido que já foi enviado ou entregue.");

        Status = StatusPedido.Cancelado;
    }
}

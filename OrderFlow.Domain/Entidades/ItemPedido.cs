namespace OrderFlow.Domain.Entidades;

public class ItemPedido
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public Guid ProdutoId { get; private set; }
    public string ProdutoNome { get; private set; } = string.Empty;
    public decimal PrecoUnitario { get; private set; }
    public int Quantidade { get; private set; }

    private ItemPedido() { }

    public ItemPedido(Guid produtoId, string produtoNome, decimal precoUnitario, int quantidade)
    {
        Id = Guid.NewGuid();
        ProdutoId = produtoId;
        ProdutoNome = produtoNome;
        PrecoUnitario = precoUnitario;
        Quantidade = quantidade;
    }

    public decimal Total => PrecoUnitario * Quantidade;
}

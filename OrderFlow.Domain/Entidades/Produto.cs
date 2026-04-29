using OrderFlow.Domain.Excecoes;

namespace OrderFlow.Domain.Entidades;

public class Produto
{
    public Guid Id { get; set; }
    public string Nome { get; private set; } = string.Empty;
    public decimal Preco { get; private set; }
    public int Estoque { get; private set; }
    
    public uint VersaoLinha { get; private set; }

    private Produto() { }

    public Produto(string nome, decimal preco, int estoqueInicial)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ExcecaoDominio("O nome do produto é obrigatório.");
        if (preco <= 0) throw new ExcecaoDominio("O preço deve ser maior que zero.");
        if (estoqueInicial < 0) throw new ExcecaoDominio("O estoque não pode ser negativo.");

        Id = Guid.NewGuid();
        Nome = nome;
        Preco = preco;
        Estoque = estoqueInicial;
    }

    public void ReduzirEstoque(int quantidade)
    {
        if (quantidade <= 0) throw new ExcecaoDominio("A quantidade a reduzir deve ser maior que zero.");
        
        if (Estoque < quantidade)
            throw new ExcecaoDominio($"Estoque insuficiente para o produto {Nome}. Disponível: {Estoque}");

        Estoque -= quantidade;
    }

    public void ReporEstoque(int quantidade)
    {
        if (quantidade <= 0) throw new ExcecaoDominio("A quantidade a repor deve ser maior que zero.");
        Estoque += quantidade;
    }
}

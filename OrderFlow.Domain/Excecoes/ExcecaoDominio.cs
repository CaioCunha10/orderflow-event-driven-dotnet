namespace OrderFlow.Domain.Excecoes;

public class ExcecaoDominio : Exception
{
    public ExcecaoDominio(string mensagem) : base(mensagem) { }
}

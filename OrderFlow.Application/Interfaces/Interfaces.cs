using OrderFlow.Domain.Entidades;

namespace OrderFlow.Application.Interfaces;

public interface IPedidoRepositorio
{
    Task<Pedido?> ObterPorIdAsync(Guid id);
    Task<List<Pedido>> ObterTodosAsync();
    Task AdicionarAsync(Pedido pedido);
    Task AtualizarAsync(Pedido pedido);
}

public interface IProdutoRepositorio
{
    Task<Produto?> ObterPorIdAsync(Guid id);
    Task<List<Produto>> ObterVariosPorIdsAsync(List<Guid> ids);
    Task AtualizarAsync(Produto produto);
}

public interface IServicoCache
{
    Task<T?> ObterAsync<T>(string chave);
    Task DefinirAsync<T>(string chave, T valor, TimeSpan? expiracao = null);
    Task RemoverAsync(string chave);
}

public interface IServicoIdempotencia
{
    Task<bool> JaFoiProcessadoAsync(Guid eventoId, string nomeConsumidor);
    Task MarcarComoProcessadoAsync(Guid eventoId, string nomeConsumidor);
}

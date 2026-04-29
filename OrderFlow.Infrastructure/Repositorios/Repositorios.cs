using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Interfaces;
using OrderFlow.Domain.Entidades;
using OrderFlow.Infrastructure.Dados;

namespace OrderFlow.Infrastructure.Repositorios;

public class PedidoRepositorio : IPedidoRepositorio
{
    private readonly PedidoDbContext _context;

    public PedidoRepositorio(PedidoDbContext context) => _context = context;

    public async Task<Pedido?> ObterPorIdAsync(Guid id) => 
        await _context.Pedidos.Include(o => o.Itens).FirstOrDefaultAsync(o => o.Id == id);

    public async Task<List<Pedido>> ObterTodosAsync() =>
        await _context.Pedidos.Include(o => o.Itens).OrderByDescending(o => o.CriadoEm).ToListAsync();

    public async Task AdicionarAsync(Pedido pedido)
    {
        await _context.Pedidos.AddAsync(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Pedido pedido)
    {
        _context.Pedidos.Update(pedido);
        await _context.SaveChangesAsync();
    }
}

public class ProdutoRepositorio : IProdutoRepositorio
{
    private readonly PedidoDbContext _context;

    public ProdutoRepositorio(PedidoDbContext context) => _context = context;

    public async Task<Produto?> ObterPorIdAsync(Guid id) => 
        await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<List<Produto>> ObterVariosPorIdsAsync(List<Guid> ids) => 
        await _context.Produtos.Where(p => ids.Contains(p.Id)).ToListAsync();

    public async Task AtualizarAsync(Produto produto)
    {
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync();
    }
}

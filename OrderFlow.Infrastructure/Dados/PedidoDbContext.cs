using Microsoft.EntityFrameworkCore;
using OrderFlow.Domain.Entidades;

namespace OrderFlow.Infrastructure.Dados;

public class PedidoDbContext : DbContext
{
    public PedidoDbContext(DbContextOptions<PedidoDbContext> options) : base(options) { }

    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<EventoProcessado> EventosProcessados => Set<EventoProcessado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pedido>(builder =>
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.EmailCliente).IsRequired().HasMaxLength(200);
            builder.HasMany(o => o.Itens).WithOne().HasForeignKey(i => i.PedidoId);
        });

        modelBuilder.Entity<ItemPedido>(builder =>
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.ProdutoNome).IsRequired().HasMaxLength(200);
            builder.Property(i => i.PrecoUnitario).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Produto>(builder =>
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Preco).HasPrecision(18, 2);
            builder.Property(p => p.VersaoLinha).IsRowVersion();
        });

        modelBuilder.Entity<EventoProcessado>(builder =>
        {
            builder.HasKey(e => new { e.EventoId, e.NomeConsumidor });
        });

        modelBuilder.Entity<Produto>().HasData(
            new Produto("Notebook Gamer", 4500m, 10) { Id = Guid.Parse("7a1b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d") },
            new Produto("Mouse Wireless", 150m, 50) { Id = Guid.Parse("8b2c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e") },
            new Produto("Monitor 4K", 2200m, 5) { Id = Guid.Parse("9c3d5e6f-7a8b-9c0d-1e2f-3a4b5c6d7e8f") }
        );

        base.OnModelCreating(modelBuilder);
    }
}

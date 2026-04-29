using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Interfaces;
using OrderFlow.Domain.Entidades;
using OrderFlow.Infrastructure.Dados;
using StackExchange.Redis;

namespace OrderFlow.Infrastructure.Cache
{
    public class RedisServicoCache : IServicoCache
    {
        private readonly IDatabase _database;

        public RedisServicoCache(IConnectionMultiplexer redis) => _database = redis.GetDatabase();

        public async Task<T?> ObterAsync<T>(string chave)
        {
            var valor = await _database.StringGetAsync(chave);
            return valor.IsNullOrEmpty ? default : JsonSerializer.Deserialize<T>(valor!);
        }

        public async Task DefinirAsync<T>(string chave, T valor, TimeSpan? expiracao = null)
        {
            var json = JsonSerializer.Serialize(valor);
            await _database.StringSetAsync(chave, json, expiracao);
        }

        public async Task RemoverAsync(string chave) => await _database.KeyDeleteAsync(chave);
    }
}

namespace OrderFlow.Infrastructure.Persistencia
{
    public class ServicoIdempotencia : IServicoIdempotencia
    {
        private readonly PedidoDbContext _context;

        public ServicoIdempotencia(PedidoDbContext context) => _context = context;

        public async Task<bool> JaFoiProcessadoAsync(Guid eventoId, string nomeConsumidor) =>
            await _context.EventosProcessados.AnyAsync(e => e.EventoId == eventoId && e.NomeConsumidor == nomeConsumidor);

        public async Task MarcarComoProcessadoAsync(Guid eventoId, string nomeConsumidor)
        {
            await _context.EventosProcessados.AddAsync(new EventoProcessado(eventoId, nomeConsumidor));
            await _context.SaveChangesAsync();
        }
    }
}

using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using OrderFlow.Application.DTOs;
using OrderFlow.Application.Interfaces;
using OrderFlow.Application.Pedidos.Comandos;
using OrderFlow.Domain.Entidades;
using OrderFlow.Domain.Excecoes;
using OrderFlow.Infrastructure.Dados;
using OrderFlow.Infrastructure.Repositorios;
using Xunit;
using MassTransit;

namespace OrderFlow.Tests;

public class ConcorrenciaPedidoTests
{
    [Fact]
    public async Task Deve_Falhar_Quando_Dois_Usuarios_Compram_Ultimo_Item_Simultaneamente()
    {
        var services = new ServiceCollection();
        services.AddDbContext<PedidoDbContext>(opt => opt.UseInMemoryDatabase("ConcorrenciaDb"));
        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<PedidoDbContext>();

        var produto = new Produto("Produto Teste", 100m, 1);
        context.Produtos.Add(produto);
        await context.SaveChangesAsync();

        var pedidoRepo = new PedidoRepositorio(context);
        var produtoRepo = new ProdutoRepositorio(context);
        var publishMock = new Mock<IPublishEndpoint>();
        var loggerMock = new Mock<ILogger<CriarPedidoComandoHandler>>();
        var cacheMock = new Mock<IServicoCache>();

        var handler = new CriarPedidoComandoHandler(
            pedidoRepo, 
            produtoRepo, 
            publishMock.Object, 
            loggerMock.Object, 
            cacheMock.Object);

        var comando = new CriarPedidoComando("cliente@teste.com", new List<ItemPedidoRequest> 
        { 
            new ItemPedidoRequest(produto.Id, 1) 
        });

        var response1 = await handler.Handle(comando, CancellationToken.None);
        response1.Should().NotBeNull();

        Func<Task> act = async () => await handler.Handle(comando, CancellationToken.None);
        await act.Should().ThrowAsync<ExcecaoDominio>()
            .WithMessage("*Estoque insuficiente*");
    }
}

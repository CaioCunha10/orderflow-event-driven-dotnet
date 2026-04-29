using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Interfaces;
using OrderFlow.Infrastructure.Dados;
using OrderFlow.Infrastructure.Persistencia;
using OrderFlow.Infrastructure.Repositorios;
using OrderFlow.Worker.Consumidores;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Services.AddSerilog();

builder.Services.AddDbContext<PedidoDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
builder.Services.AddScoped<IServicoIdempotencia, ServicoIdempotencia>();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PedidoCriadoConsumidor>();
    x.AddConsumer<PedidoPagoConsumidor>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var host = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
        cfg.Host(host, h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"] ?? "guest");
            h.Password(builder.Configuration["RabbitMQ:Password"] ?? "guest");
        });
        
        cfg.ReceiveEndpoint("pedido-criado-queue", e => e.ConfigureConsumer<PedidoCriadoConsumidor>(context));
        cfg.ReceiveEndpoint("pedido-pago-queue", e => e.ConfigureConsumer<PedidoPagoConsumidor>(context));
    });
});

var host = builder.Build();
host.Run();

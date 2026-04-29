using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace OrderFlow.Application.Comportamentos;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var nomeRequisicao = typeof(TRequest).Name;
        _logger.LogInformation("Iniciando requisição {NomeRequisicao}", nomeRequisicao);
        
        var cronometro = Stopwatch.StartNew();
        var resposta = await next();
        cronometro.Stop();

        _logger.LogInformation("Finalizada requisição {NomeRequisicao} em {Tempo}ms", nomeRequisicao, cronometro.ElapsedMilliseconds);

        return resposta;
    }
}

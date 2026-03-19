using AgendaTarefas.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AgendaTarefas.Api.Middleware;

internal sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken ct)
    {
        var (statusCode, titulo, detalhe) = exception switch
        {
            TarefaNaoEncontradaException ex => (StatusCodes.Status404NotFound, "Recurso não encontrado", ex.Message),
            OperacaoNaoPermitidaException ex => (StatusCodes.Status409Conflict, "Operação não permitida", ex.Message),
            ArgumentException ex => (StatusCodes.Status400BadRequest, "Dados inválidos", ex.Message),
            ValidationException ex => (StatusCodes.Status422UnprocessableEntity, "Erro de validação", FormatarErrosValidacao(ex)),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno do servidor", "Ocorreu um erro inesperado.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
            _logger.LogError(exception, "Exceção não tratada: {Message}", exception.Message);
        else
            _logger.LogWarning("Erro de negócio {Status}: {Message}", statusCode, detalhe);

        context.Response.StatusCode = statusCode;

        var problema = new ProblemDetails
        {
            Status = statusCode,
            Title = titulo,
            Detail = detalhe,
            Instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(problema, ct);
        return true;
    }

    private static string FormatarErrosValidacao(ValidationException ex) =>
        string.Join(" | ", ex.Errors.Select(e => e.ErrorMessage));
}

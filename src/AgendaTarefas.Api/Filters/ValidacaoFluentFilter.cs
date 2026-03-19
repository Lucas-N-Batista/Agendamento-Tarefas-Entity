using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AgendaTarefas.Api.Filters;

public sealed class ValidacaoFluentFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _serviceProvider;

    public ValidacaoFluentFilter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var (_, value) in context.ActionArguments)
        {
            if (value is null) continue;

            var validatorType = typeof(IValidator<>).MakeGenericType(value.GetType());
            if (_serviceProvider.GetService(validatorType) is IValidator validator)
            {
                var validationContext = new ValidationContext<object>(value);
                var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);
                if (!result.IsValid)
                {
                    var problema = new ValidationProblemDetails
                    {
                        Status = StatusCodes.Status422UnprocessableEntity,
                        Title = "Erro de validação",
                        Instance = context.HttpContext.Request.Path
                    };

                    foreach (var erro in result.Errors)
                    {
                        if (!problema.Errors.ContainsKey(erro.PropertyName))
                            problema.Errors[erro.PropertyName] = [];

                        var erros = problema.Errors[erro.PropertyName].ToList();
                        erros.Add(erro.ErrorMessage);
                        problema.Errors[erro.PropertyName] = erros.ToArray();
                    }

                    context.Result = new UnprocessableEntityObjectResult(problema);
                    return;
                }
            }
        }

        await next();
    }
}

using AgendaTarefas.Application.Interfaces;
using AgendaTarefas.Application.Services;
using AgendaTarefas.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace AgendaTarefas.Application;

public static class ApplicationExtensions
{
    public static IServiceCollection AdicionarAplicacao(this IServiceCollection services)
    {
        services.AddScoped<IServicoDeTarefa, ServicoDeTarefa>();
        services.AddValidatorsFromAssemblyContaining<CriarTarefaValidator>();
        return services;
    }
}

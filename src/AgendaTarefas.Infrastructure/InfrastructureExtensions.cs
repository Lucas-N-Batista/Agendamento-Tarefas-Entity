using AgendaTarefas.Domain.Interfaces;
using AgendaTarefas.Infrastructure.Data;
using AgendaTarefas.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AgendaTarefas.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<AgendaDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IRepositorioTarefa, RepositorioTarefa>();

        return services;
    }
}

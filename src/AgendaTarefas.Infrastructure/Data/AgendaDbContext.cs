using AgendaTarefas.Domain.Entities;
using AgendaTarefas.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace AgendaTarefas.Infrastructure.Data;

public sealed class AgendaDbContext : DbContext
{
    public AgendaDbContext(DbContextOptions<AgendaDbContext> options) : base(options) { }

    public DbSet<TarefaItem> Tarefas => Set<TarefaItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TarefaItemConfiguration());
    }
}

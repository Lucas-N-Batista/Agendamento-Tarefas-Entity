using AgendaTarefas.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgendaTarefas.Infrastructure.Data.Configurations;

internal sealed class TarefaItemConfiguration : IEntityTypeConfiguration<TarefaItem>
{
    public void Configure(EntityTypeBuilder<TarefaItem> builder)
    {
        builder.ToTable("Tarefas");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        builder.Property(t => t.Titulo)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Descricao)
            .HasMaxLength(2000);

        builder.Property(t => t.DataCriacao)
            .IsRequired();

        builder.Property(t => t.DataVencimento);

        builder.Property(t => t.DataConclusao);

        builder.Property(t => t.Situacao)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(t => t.Prioridade)
            .IsRequired()
            .HasConversion<int>();

        builder.HasIndex(t => t.Situacao);
        builder.HasIndex(t => t.Prioridade);
        builder.HasIndex(t => t.DataVencimento);
    }
}

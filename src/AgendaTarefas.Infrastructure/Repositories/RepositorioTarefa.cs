using AgendaTarefas.Domain.Entities;
using AgendaTarefas.Domain.Enums;
using AgendaTarefas.Domain.Interfaces;
using AgendaTarefas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgendaTarefas.Infrastructure.Repositories;

public sealed class RepositorioTarefa : IRepositorioTarefa
{
    private readonly AgendaDbContext _context;

    public RepositorioTarefa(AgendaDbContext context)
    {
        _context = context;
    }

    public async Task<TarefaItem?> ObterPorIdAsync(int id, CancellationToken ct = default) =>
        await _context.Tarefas.FindAsync([id], ct);

    public async Task<IReadOnlyList<TarefaItem>> ListarAsync(CancellationToken ct = default)
    {
        var tarefas = await _context.Tarefas
            .OrderBy(t => t.Prioridade == PrioridadeTarefa.Critica ? 0
                        : t.Prioridade == PrioridadeTarefa.Alta ? 1
                        : t.Prioridade == PrioridadeTarefa.Media ? 2 : 3)
            .ThenBy(t => t.DataVencimento ?? DateTime.MaxValue)
            .ToListAsync(ct);

        return tarefas.AsReadOnly();
    }

    public async Task<IReadOnlyList<TarefaItem>> FiltrarAsync(
        SituacaoTarefa? situacao,
        PrioridadeTarefa? prioridade,
        DateTime? dataVencimento,
        CancellationToken ct = default)
    {
        var query = _context.Tarefas.AsQueryable();

        if (situacao.HasValue)
            query = query.Where(t => t.Situacao == situacao.Value);

        if (prioridade.HasValue)
            query = query.Where(t => t.Prioridade == prioridade.Value);

        if (dataVencimento.HasValue)
            query = query.Where(t => t.DataVencimento.HasValue && t.DataVencimento.Value.Date == dataVencimento.Value.Date);

        var resultado = await query
            .OrderByDescending(t => t.Prioridade)
            .ThenBy(t => t.DataVencimento ?? DateTime.MaxValue)
            .ToListAsync(ct);

        return resultado.AsReadOnly();
    }

    public async Task<TarefaItem> AdicionarAsync(TarefaItem tarefa, CancellationToken ct = default)
    {
        _context.Tarefas.Add(tarefa);
        await _context.SaveChangesAsync(ct);
        return tarefa;
    }

    public async Task AtualizarAsync(TarefaItem tarefa, CancellationToken ct = default)
    {
        _context.Tarefas.Update(tarefa);
        await _context.SaveChangesAsync(ct);
    }

    public async Task RemoverAsync(TarefaItem tarefa, CancellationToken ct = default)
    {
        _context.Tarefas.Remove(tarefa);
        await _context.SaveChangesAsync(ct);
    }
}

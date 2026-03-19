using AgendaTarefas.Domain.Entities;
using AgendaTarefas.Domain.Enums;

namespace AgendaTarefas.Domain.Interfaces;

public interface IRepositorioTarefa
{
    Task<TarefaItem?> ObterPorIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<TarefaItem>> ListarAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TarefaItem>> FiltrarAsync(SituacaoTarefa? situacao, PrioridadeTarefa? prioridade, DateTime? dataVencimento, CancellationToken ct = default);
    Task<TarefaItem> AdicionarAsync(TarefaItem tarefa, CancellationToken ct = default);
    Task AtualizarAsync(TarefaItem tarefa, CancellationToken ct = default);
    Task RemoverAsync(TarefaItem tarefa, CancellationToken ct = default);
}

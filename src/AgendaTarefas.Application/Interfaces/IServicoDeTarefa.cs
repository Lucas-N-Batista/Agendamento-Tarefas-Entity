using AgendaTarefas.Application.DTOs;

namespace AgendaTarefas.Application.Interfaces;

public interface IServicoDeTarefa
{
    Task<TarefaRespostaDto> CriarAsync(CriarTarefaDto dto, CancellationToken ct = default);
    Task<TarefaRespostaDto?> ObterPorIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<TarefaRespostaDto>> ListarAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TarefaRespostaDto>> FiltrarAsync(FiltroTarefaDto filtro, CancellationToken ct = default);
    Task<TarefaRespostaDto> AtualizarAsync(int id, AtualizarTarefaDto dto, CancellationToken ct = default);
    Task RemoverAsync(int id, CancellationToken ct = default);
    Task<TarefaRespostaDto> AlterarSituacaoAsync(int id, bool concluir, CancellationToken ct = default);
}

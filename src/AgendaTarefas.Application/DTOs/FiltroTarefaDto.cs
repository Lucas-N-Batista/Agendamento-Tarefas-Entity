using AgendaTarefas.Domain.Enums;

namespace AgendaTarefas.Application.DTOs;

public record FiltroTarefaDto(
    SituacaoTarefa? Situacao = null,
    PrioridadeTarefa? Prioridade = null,
    DateTime? DataVencimento = null
);

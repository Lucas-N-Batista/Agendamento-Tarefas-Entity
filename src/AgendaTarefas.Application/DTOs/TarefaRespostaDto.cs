using AgendaTarefas.Domain.Enums;

namespace AgendaTarefas.Application.DTOs;

public record TarefaRespostaDto(
    int Id,
    string Titulo,
    string? Descricao,
    DateTime DataCriacao,
    DateTime? DataVencimento,
    DateTime? DataConclusao,
    SituacaoTarefa Situacao,
    PrioridadeTarefa Prioridade
);

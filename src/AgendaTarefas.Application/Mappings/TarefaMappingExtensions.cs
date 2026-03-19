using AgendaTarefas.Application.DTOs;
using AgendaTarefas.Domain.Entities;

namespace AgendaTarefas.Application.Mappings;

internal static class TarefaMappingExtensions
{
    internal static TarefaRespostaDto ParaDto(this TarefaItem tarefa) =>
        new(
            tarefa.Id,
            tarefa.Titulo,
            tarefa.Descricao,
            tarefa.DataCriacao,
            tarefa.DataVencimento,
            tarefa.DataConclusao,
            tarefa.Situacao,
            tarefa.Prioridade
        );
}

using AgendaTarefas.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AgendaTarefas.Application.DTOs;

public record AtualizarTarefaDto(
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
    string Titulo,
    string? Descricao,
    DateTime? DataVencimento,
    PrioridadeTarefa Prioridade
);

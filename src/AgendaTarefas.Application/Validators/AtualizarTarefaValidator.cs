using AgendaTarefas.Application.DTOs;
using FluentValidation;

namespace AgendaTarefas.Application.Validators;

public sealed class AtualizarTarefaValidator : AbstractValidator<AtualizarTarefaDto>
{
    public AtualizarTarefaValidator()
    {
        RuleFor(x => x.Titulo)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .MaximumLength(200).WithMessage("O título deve ter no máximo 200 caracteres.");

        RuleFor(x => x.DataVencimento)
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date)
            .When(x => x.DataVencimento.HasValue)
            .WithMessage("A data de vencimento não pode ser no passado.");

        RuleFor(x => x.Prioridade)
            .IsInEnum().WithMessage("Prioridade inválida.");
    }
}

using AgendaTarefas.Domain.Enums;
using AgendaTarefas.Domain.Exceptions;

namespace AgendaTarefas.Domain.Entities;

public sealed class TarefaItem
{
    public int Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataVencimento { get; private set; }
    public DateTime? DataConclusao { get; private set; }
    public SituacaoTarefa Situacao { get; private set; }
    public PrioridadeTarefa Prioridade { get; private set; }

    // EF Core constructor
    private TarefaItem() { }

    public TarefaItem(string titulo, string? descricao, DateTime? dataVencimento, PrioridadeTarefa prioridade)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título da tarefa não pode ser vazio.", nameof(titulo));

        if (titulo.Length > 200)
            throw new ArgumentException("O título não pode exceder 200 caracteres.", nameof(titulo));

        if (dataVencimento.HasValue && dataVencimento.Value < DateTime.UtcNow.Date)
            throw new ArgumentException("A data de vencimento não pode ser no passado.", nameof(dataVencimento));

        Titulo = titulo.Trim();
        Descricao = descricao?.Trim();
        DataCriacao = DateTime.UtcNow;
        DataVencimento = dataVencimento;
        Situacao = SituacaoTarefa.Pendente;
        Prioridade = prioridade;
    }

    public void AtualizarDetalhes(string titulo, string? descricao, DateTime? dataVencimento, PrioridadeTarefa prioridade)
    {
        if (Situacao == SituacaoTarefa.Concluida)
            throw new OperacaoNaoPermitidaException("Não é possível editar uma tarefa já concluída.");

        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título da tarefa não pode ser vazio.", nameof(titulo));

        if (titulo.Length > 200)
            throw new ArgumentException("O título não pode exceder 200 caracteres.", nameof(titulo));

        if (dataVencimento.HasValue && dataVencimento.Value < DateTime.UtcNow.Date)
            throw new ArgumentException("A data de vencimento não pode ser no passado.", nameof(dataVencimento));

        Titulo = titulo.Trim();
        Descricao = descricao?.Trim();
        DataVencimento = dataVencimento;
        Prioridade = prioridade;
    }

    public void Concluir()
    {
        if (Situacao == SituacaoTarefa.Cancelada)
            throw new OperacaoNaoPermitidaException("Não é possível concluir uma tarefa cancelada.");

        if (Situacao == SituacaoTarefa.Concluida)
            throw new OperacaoNaoPermitidaException("A tarefa já está concluída.");

        Situacao = SituacaoTarefa.Concluida;
        DataConclusao = DateTime.UtcNow;
    }

    public void ReabrirComoPendente()
    {
        if (Situacao == SituacaoTarefa.Cancelada)
            throw new OperacaoNaoPermitidaException("Não é possível reabrir uma tarefa cancelada.");

        Situacao = SituacaoTarefa.Pendente;
        DataConclusao = null;
    }

    public void Cancelar()
    {
        if (Situacao == SituacaoTarefa.Concluida)
            throw new OperacaoNaoPermitidaException("Não é possível cancelar uma tarefa já concluída.");

        Situacao = SituacaoTarefa.Cancelada;
    }

    public void IniciarAndamento()
    {
        if (Situacao != SituacaoTarefa.Pendente)
            throw new OperacaoNaoPermitidaException("Somente tarefas pendentes podem ser iniciadas.");

        Situacao = SituacaoTarefa.EmAndamento;
    }
}

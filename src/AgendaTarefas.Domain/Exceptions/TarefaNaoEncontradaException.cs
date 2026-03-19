namespace AgendaTarefas.Domain.Exceptions;

public sealed class TarefaNaoEncontradaException : KeyNotFoundException
{
    public int TarefaId { get; }

    public TarefaNaoEncontradaException(int id)
        : base($"Tarefa com Id {id} não foi encontrada.")
    {
        TarefaId = id;
    }
}

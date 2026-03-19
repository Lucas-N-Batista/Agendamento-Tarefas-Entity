namespace AgendaTarefas.Domain.Exceptions;

public sealed class OperacaoNaoPermitidaException : InvalidOperationException
{
    public OperacaoNaoPermitidaException(string mensagem) : base(mensagem) { }
}

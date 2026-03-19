using AgendaTarefas.Domain.Entities;
using AgendaTarefas.Domain.Enums;
using AgendaTarefas.Domain.Exceptions;
using FluentAssertions;

namespace AgendaTarefas.UnitTests.Domain;

public class TarefaItemTests
{
    // ─── Criação ───────────────────────────────────────────────────────────────

    [Fact]
    public void Criar_ComDadosValidos_DeveCriarTarefaPendente()
    {
        // Arrange & Act
        var tarefa = new TarefaItem("Implementar autenticação", "Usar JWT Bearer", null, PrioridadeTarefa.Alta);

        // Assert
        tarefa.Titulo.Should().Be("Implementar autenticação");
        tarefa.Descricao.Should().Be("Usar JWT Bearer");
        tarefa.Situacao.Should().Be(SituacaoTarefa.Pendente);
        tarefa.Prioridade.Should().Be(PrioridadeTarefa.Alta);
        tarefa.DataCriacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        tarefa.DataConclusao.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null!)]
    public void Criar_ComTituloInvalido_DeveLancarArgumentException(string? titulo)
    {
        // Act
        var acao = () => new TarefaItem(titulo!, "Descrição", null, PrioridadeTarefa.Media);

        // Assert
        acao.Should().Throw<ArgumentException>().WithParameterName("titulo");
    }

    [Fact]
    public void Criar_ComTituloMaiorQue200Caracteres_DeveLancarArgumentException()
    {
        var tituloLongo = new string('x', 201);

        var acao = () => new TarefaItem(tituloLongo, null, null, PrioridadeTarefa.Baixa);

        acao.Should().Throw<ArgumentException>().WithParameterName("titulo");
    }

    [Fact]
    public void Criar_ComDataVencimentoNoPassado_DeveLancarArgumentException()
    {
        var dataPassada = DateTime.UtcNow.Date.AddDays(-1);

        var acao = () => new TarefaItem("Título", null, dataPassada, PrioridadeTarefa.Media);

        acao.Should().Throw<ArgumentException>().WithParameterName("dataVencimento");
    }

    [Fact]
    public void Criar_RemoveEspacosTituloEDescricao()
    {
        var tarefa = new TarefaItem("  Limpar cache  ", "  memória  ", null, PrioridadeTarefa.Baixa);

        tarefa.Titulo.Should().Be("Limpar cache");
        tarefa.Descricao.Should().Be("memória");
    }

    // ─── Conclusão ─────────────────────────────────────────────────────────────

    [Fact]
    public void Concluir_TarefaPendente_DeveDefinirSituacaoConcluida()
    {
        var tarefa = new TarefaItem("Tarefa", null, null, PrioridadeTarefa.Media);

        tarefa.Concluir();

        tarefa.Situacao.Should().Be(SituacaoTarefa.Concluida);
        tarefa.DataConclusao.Should().NotBeNull();
        tarefa.DataConclusao!.Value.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Concluir_TarefaJaConcluida_DeveLancarOperacaoNaoPermitida()
    {
        var tarefa = new TarefaItem("Tarefa", null, null, PrioridadeTarefa.Media);
        tarefa.Concluir();

        var acao = tarefa.Concluir;

        acao.Should().Throw<OperacaoNaoPermitidaException>();
    }

    [Fact]
    public void Concluir_TarefaCancelada_DeveLancarOperacaoNaoPermitida()
    {
        var tarefa = new TarefaItem("Tarefa", null, null, PrioridadeTarefa.Media);
        tarefa.Cancelar();

        var acao = tarefa.Concluir;

        acao.Should().Throw<OperacaoNaoPermitidaException>();
    }

    // ─── Reabertura ────────────────────────────────────────────────────────────

    [Fact]
    public void Reabrir_TarefaConcluida_DeveRetornarParaPendente()
    {
        var tarefa = new TarefaItem("Tarefa", null, null, PrioridadeTarefa.Baixa);
        tarefa.Concluir();

        tarefa.ReabrirComoPendente();

        tarefa.Situacao.Should().Be(SituacaoTarefa.Pendente);
        tarefa.DataConclusao.Should().BeNull();
    }

    [Fact]
    public void Reabrir_TarefaCancelada_DeveLancarOperacaoNaoPermitida()
    {
        var tarefa = new TarefaItem("Tarefa", null, null, PrioridadeTarefa.Baixa);
        tarefa.Cancelar();

        var acao = tarefa.ReabrirComoPendente;

        acao.Should().Throw<OperacaoNaoPermitidaException>();
    }

    // ─── Cancelamento ──────────────────────────────────────────────────────────

    [Fact]
    public void Cancelar_TarefaEmAndamento_DeveDefinirSituacaoCancelada()
    {
        var tarefa = new TarefaItem("Tarefa", null, null, PrioridadeTarefa.Critica);
        tarefa.IniciarAndamento();

        tarefa.Cancelar();

        tarefa.Situacao.Should().Be(SituacaoTarefa.Cancelada);
    }

    [Fact]
    public void Cancelar_TarefaConcluida_DeveLancarOperacaoNaoPermitida()
    {
        var tarefa = new TarefaItem("Tarefa", null, null, PrioridadeTarefa.Media);
        tarefa.Concluir();

        var acao = tarefa.Cancelar;

        acao.Should().Throw<OperacaoNaoPermitidaException>();
    }

    // ─── Atualização ───────────────────────────────────────────────────────────

    [Fact]
    public void Atualizar_TarefaPendente_DeveAlterarDados()
    {
        var tarefa = new TarefaItem("Título antigo", null, null, PrioridadeTarefa.Baixa);
        var novaData = DateTime.UtcNow.Date.AddDays(10);

        tarefa.AtualizarDetalhes("Título novo", "Nova descrição", novaData, PrioridadeTarefa.Alta);

        tarefa.Titulo.Should().Be("Título novo");
        tarefa.Descricao.Should().Be("Nova descrição");
        tarefa.DataVencimento.Should().Be(novaData);
        tarefa.Prioridade.Should().Be(PrioridadeTarefa.Alta);
    }

    [Fact]
    public void Atualizar_TarefaConcluida_DeveLancarOperacaoNaoPermitida()
    {
        var tarefa = new TarefaItem("Título", null, null, PrioridadeTarefa.Media);
        tarefa.Concluir();

        var acao = () => tarefa.AtualizarDetalhes("Novo título", null, null, PrioridadeTarefa.Alta);

        acao.Should().Throw<OperacaoNaoPermitidaException>();
    }

    // ─── Andamento ─────────────────────────────────────────────────────────────

    [Fact]
    public void IniciarAndamento_TarefaPendente_DeveAlterarParaEmAndamento()
    {
        var tarefa = new TarefaItem("Tarefa", null, null, PrioridadeTarefa.Alta);

        tarefa.IniciarAndamento();

        tarefa.Situacao.Should().Be(SituacaoTarefa.EmAndamento);
    }

    [Fact]
    public void IniciarAndamento_TarefaNaoPendente_DeveLancarOperacaoNaoPermitida()
    {
        var tarefa = new TarefaItem("Tarefa", null, null, PrioridadeTarefa.Alta);
        tarefa.Concluir();

        var acao = tarefa.IniciarAndamento;

        acao.Should().Throw<OperacaoNaoPermitidaException>();
    }
}

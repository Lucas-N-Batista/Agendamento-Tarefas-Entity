using AgendaTarefas.Application.DTOs;
using AgendaTarefas.Application.Services;
using AgendaTarefas.Domain.Entities;
using AgendaTarefas.Domain.Enums;
using AgendaTarefas.Domain.Exceptions;
using AgendaTarefas.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace AgendaTarefas.UnitTests.Application;

public class ServicoDeTarefaTests
{
    private readonly Mock<IRepositorioTarefa> _repositorioMock;
    private readonly ServicoDeTarefa _servico;

    public ServicoDeTarefaTests()
    {
        _repositorioMock = new Mock<IRepositorioTarefa>();
        _servico = new ServicoDeTarefa(_repositorioMock.Object, NullLogger<ServicoDeTarefa>.Instance);
    }

    // ─── Criar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task CriarAsync_ComDadosValidos_DeveRetornarTarefaCriada()
    {
        // Arrange
        var dto = new CriarTarefaDto("Deploy na produção", null, null, PrioridadeTarefa.Alta);
        _repositorioMock
            .Setup(r => r.AdicionarAsync(It.IsAny<TarefaItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TarefaItem t, CancellationToken _) => t);

        // Act
        var resultado = await _servico.CriarAsync(dto);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Titulo.Should().Be("Deploy na produção");
        resultado.Situacao.Should().Be(SituacaoTarefa.Pendente);
        resultado.Prioridade.Should().Be(PrioridadeTarefa.Alta);
        _repositorioMock.Verify(r => r.AdicionarAsync(It.IsAny<TarefaItem>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // ─── Obter por Id ──────────────────────────────────────────────────────────

    [Fact]
    public async Task ObterPorIdAsync_QuandoEncontrada_DeveRetornarDto()
    {
        var tarefa = new TarefaItem("CI/CD Pipeline", null, null, PrioridadeTarefa.Critica);
        _repositorioMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tarefa);

        var resultado = await _servico.ObterPorIdAsync(1);

        resultado.Should().NotBeNull();
        resultado!.Titulo.Should().Be("CI/CD Pipeline");
    }

    [Fact]
    public async Task ObterPorIdAsync_QuandoNaoEncontrada_DeveRetornarNull()
    {
        _repositorioMock
            .Setup(r => r.ObterPorIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TarefaItem?)null);

        var resultado = await _servico.ObterPorIdAsync(99);

        resultado.Should().BeNull();
    }

    // ─── Listar ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ListarAsync_DeveRetornarTodosDtosEmOrdem()
    {
        var tarefas = new List<TarefaItem>
        {
            new("Tarefa A", null, null, PrioridadeTarefa.Baixa),
            new("Tarefa B", null, null, PrioridadeTarefa.Alta)
        };
        _repositorioMock
            .Setup(r => r.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(tarefas.AsReadOnly());

        var resultado = await _servico.ListarAsync();

        resultado.Should().HaveCount(2);
        resultado.Select(r => r.Titulo).Should().BeEquivalentTo(["Tarefa A", "Tarefa B"]);
    }

    // ─── Atualizar ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task AtualizarAsync_ComIdValido_DeveAtualizarERetornarDto()
    {
        var tarefa = new TarefaItem("Título antigo", null, null, PrioridadeTarefa.Baixa);
        var dto = new AtualizarTarefaDto("Título novo", "Nova descrição", null, PrioridadeTarefa.Alta);

        _repositorioMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tarefa);
        _repositorioMock
            .Setup(r => r.AtualizarAsync(It.IsAny<TarefaItem>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var resultado = await _servico.AtualizarAsync(1, dto);

        resultado.Titulo.Should().Be("Título novo");
        resultado.Prioridade.Should().Be(PrioridadeTarefa.Alta);
        _repositorioMock.Verify(r => r.AtualizarAsync(tarefa, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AtualizarAsync_ComIdInexistente_DeveLancarTarefaNaoEncontrada()
    {
        var dto = new AtualizarTarefaDto("Título", null, null, PrioridadeTarefa.Media);
        _repositorioMock
            .Setup(r => r.ObterPorIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TarefaItem?)null);

        var acao = async () => await _servico.AtualizarAsync(999, dto);

        await acao.Should().ThrowAsync<TarefaNaoEncontradaException>()
            .Where(ex => ex.TarefaId == 999);
    }

    // ─── Remover ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task RemoverAsync_ComIdValido_DeveRemoverUmaVez()
    {
        var tarefa = new TarefaItem("Para remover", null, null, PrioridadeTarefa.Baixa);
        _repositorioMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tarefa);
        _repositorioMock
            .Setup(r => r.RemoverAsync(tarefa, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await _servico.RemoverAsync(1);

        _repositorioMock.Verify(r => r.RemoverAsync(tarefa, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RemoverAsync_ComIdInexistente_DeveLancarTarefaNaoEncontrada()
    {
        _repositorioMock
            .Setup(r => r.ObterPorIdAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TarefaItem?)null);

        var acao = async () => await _servico.RemoverAsync(42);

        await acao.Should().ThrowAsync<TarefaNaoEncontradaException>();
    }

    // ─── AlterarSituacao ───────────────────────────────────────────────────────

    [Fact]
    public async Task AlterarSituacaoAsync_Concluir_DeveRetornarTarefaConcluida()
    {
        var tarefa = new TarefaItem("Revisar PR", null, null, PrioridadeTarefa.Media);
        _repositorioMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tarefa);
        _repositorioMock
            .Setup(r => r.AtualizarAsync(It.IsAny<TarefaItem>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var resultado = await _servico.AlterarSituacaoAsync(1, concluir: true);

        resultado.Situacao.Should().Be(SituacaoTarefa.Concluida);
        resultado.DataConclusao.Should().NotBeNull();
    }

    [Fact]
    public async Task AlterarSituacaoAsync_Reabrir_DeveRetornarTarefaPendente()
    {
        var tarefa = new TarefaItem("Revisar docs", null, null, PrioridadeTarefa.Baixa);
        tarefa.Concluir();
        _repositorioMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tarefa);
        _repositorioMock
            .Setup(r => r.AtualizarAsync(It.IsAny<TarefaItem>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var resultado = await _servico.AlterarSituacaoAsync(1, concluir: false);

        resultado.Situacao.Should().Be(SituacaoTarefa.Pendente);
        resultado.DataConclusao.Should().BeNull();
    }

    // ─── Filtrar ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task FiltrarAsync_PorSituacao_DeveRetornarApenasFiltrados()
    {
        var tarefas = new List<TarefaItem>
        {
            new("Tarefa filtrada", null, null, PrioridadeTarefa.Alta)
        };
        var filtro = new FiltroTarefaDto(Situacao: SituacaoTarefa.Pendente);

        _repositorioMock
            .Setup(r => r.FiltrarAsync(SituacaoTarefa.Pendente, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tarefas.AsReadOnly());

        var resultado = await _servico.FiltrarAsync(filtro);

        resultado.Should().HaveCount(1);
        resultado[0].Titulo.Should().Be("Tarefa filtrada");
    }
}

using System.Net;
using System.Net.Http.Json;
using AgendaTarefas.Application.DTOs;
using AgendaTarefas.Domain.Enums;
using AgendaTarefas.IntegrationTests.Fixtures;
using FluentAssertions;

namespace AgendaTarefas.IntegrationTests.Api;

public sealed class TarefasControllerIntegrationTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public TarefasControllerIntegrationTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
        // Garantir banco criado
        factory.CriarContexto();
    }

    // ─── POST /api/tarefas ─────────────────────────────────────────────────────

    [Fact]
    public async Task POST_CriarTarefa_ComDadosValidos_Retorna201ECorpoCorreto()
    {
        // Arrange
        var payload = new CriarTarefaDto(
            "Implementar autenticação JWT",
            "Usar Bearer token com refresh",
            DateTime.UtcNow.Date.AddDays(7),
            PrioridadeTarefa.Alta
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/tarefas", payload);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var tarefa = await response.Content.ReadFromJsonAsync<TarefaRespostaDto>();
        tarefa.Should().NotBeNull();
        tarefa!.Titulo.Should().Be("Implementar autenticação JWT");
        tarefa.Situacao.Should().Be(SituacaoTarefa.Pendente);
        tarefa.Prioridade.Should().Be(PrioridadeTarefa.Alta);
        tarefa.Id.Should().BeGreaterThan(0);
        response.Headers.Location.Should().NotBeNull();
    }

    [Fact]
    public async Task POST_CriarTarefa_ComTituloVazio_Retorna422()
    {
        var payload = new CriarTarefaDto("", null, null, PrioridadeTarefa.Media);

        var response = await _client.PostAsJsonAsync("/api/tarefas", payload);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    // ─── GET /api/tarefas ──────────────────────────────────────────────────────

    [Fact]
    public async Task GET_ListarTarefas_Retorna200EListagem()
    {
        // Criar uma tarefa primeiro
        await _client.PostAsJsonAsync("/api/tarefas",
            new CriarTarefaDto("Tarefa para listar", null, null, PrioridadeTarefa.Baixa));

        var response = await _client.GetAsync("/api/tarefas");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tarefas = await response.Content.ReadFromJsonAsync<List<TarefaRespostaDto>>();
        tarefas.Should().NotBeNull();
        tarefas!.Should().NotBeEmpty();
    }

    // ─── GET /api/tarefas/{id} ─────────────────────────────────────────────────

    [Fact]
    public async Task GET_ObterPorId_TarefaExistente_Retorna200()
    {
        // Criar primeiro
        var criacao = await _client.PostAsJsonAsync("/api/tarefas",
            new CriarTarefaDto("Buscar pelo Id", null, null, PrioridadeTarefa.Media));
        var criada = await criacao.Content.ReadFromJsonAsync<TarefaRespostaDto>();

        var response = await _client.GetAsync($"/api/tarefas/{criada!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tarefa = await response.Content.ReadFromJsonAsync<TarefaRespostaDto>();
        tarefa!.Id.Should().Be(criada.Id);
    }

    [Fact]
    public async Task GET_ObterPorId_TarefaInexistente_Retorna404()
    {
        var response = await _client.GetAsync("/api/tarefas/999999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ─── PUT /api/tarefas/{id} ─────────────────────────────────────────────────

    [Fact]
    public async Task PUT_AtualizarTarefa_ComDadosValidos_Retorna200ComDadosAtualizados()
    {
        var criacao = await _client.PostAsJsonAsync("/api/tarefas",
            new CriarTarefaDto("Título original", null, null, PrioridadeTarefa.Baixa));
        var criada = await criacao.Content.ReadFromJsonAsync<TarefaRespostaDto>();

        var atualizacao = new AtualizarTarefaDto("Título atualizado", "Nova descrição", null, PrioridadeTarefa.Alta);
        var response = await _client.PutAsJsonAsync($"/api/tarefas/{criada!.Id}", atualizacao);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var atualizada = await response.Content.ReadFromJsonAsync<TarefaRespostaDto>();
        atualizada!.Titulo.Should().Be("Título atualizado");
        atualizada.Prioridade.Should().Be(PrioridadeTarefa.Alta);
    }

    // ─── DELETE /api/tarefas/{id} ──────────────────────────────────────────────

    [Fact]
    public async Task DELETE_RemoverTarefa_TarefaExistente_Retorna204()
    {
        var criacao = await _client.PostAsJsonAsync("/api/tarefas",
            new CriarTarefaDto("Para deletar", null, null, PrioridadeTarefa.Baixa));
        var criada = await criacao.Content.ReadFromJsonAsync<TarefaRespostaDto>();

        var response = await _client.DeleteAsync($"/api/tarefas/{criada!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verificar deleção
        var get = await _client.GetAsync($"/api/tarefas/{criada.Id}");
        get.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ─── PATCH /api/tarefas/{id}/situacao ─────────────────────────────────────

    [Fact]
    public async Task PATCH_ConcluirTarefa_Retorna200TarefaConcluida()
    {
        var criacao = await _client.PostAsJsonAsync("/api/tarefas",
            new CriarTarefaDto("Concluir tarefa", null, null, PrioridadeTarefa.Media));
        var criada = await criacao.Content.ReadFromJsonAsync<TarefaRespostaDto>();

        var response = await _client.PatchAsync($"/api/tarefas/{criada!.Id}/situacao?concluir=true", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var concluida = await response.Content.ReadFromJsonAsync<TarefaRespostaDto>();
        concluida!.Situacao.Should().Be(SituacaoTarefa.Concluida);
        concluida.DataConclusao.Should().NotBeNull();
    }

    [Fact]
    public async Task PATCH_ReabrirTarefa_Retorna200TarefaPendente()
    {
        var criacao = await _client.PostAsJsonAsync("/api/tarefas",
            new CriarTarefaDto("Reabrir tarefa", null, null, PrioridadeTarefa.Media));
        var criada = await criacao.Content.ReadFromJsonAsync<TarefaRespostaDto>();

        // Concluir primeiro
        await _client.PatchAsync($"/api/tarefas/{criada!.Id}/situacao?concluir=true", null);

        // Reabrir
        var response = await _client.PatchAsync($"/api/tarefas/{criada.Id}/situacao?concluir=false", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var reaberta = await response.Content.ReadFromJsonAsync<TarefaRespostaDto>();
        reaberta!.Situacao.Should().Be(SituacaoTarefa.Pendente);
        reaberta.DataConclusao.Should().BeNull();
    }

    // ─── GET /api/tarefas/filtro ───────────────────────────────────────────────

    [Fact]
    public async Task GET_FiltrarPorSituacao_Retorna200ApenasSituacaoFiltrada()
    {
        await _client.PostAsJsonAsync("/api/tarefas",
            new CriarTarefaDto("Filtrar pendente", null, null, PrioridadeTarefa.Baixa));

        var response = await _client.GetAsync("/api/tarefas/filtro?situacao=0"); // 0 = Pendente

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tarefas = await response.Content.ReadFromJsonAsync<List<TarefaRespostaDto>>();
        tarefas.Should().NotBeNull();
        tarefas!.All(t => t.Situacao == SituacaoTarefa.Pendente).Should().BeTrue();
    }
}

using AgendaTarefas.Application.DTOs;
using AgendaTarefas.Application.Interfaces;
using AgendaTarefas.Application.Mappings;
using AgendaTarefas.Domain.Entities;
using AgendaTarefas.Domain.Exceptions;
using AgendaTarefas.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace AgendaTarefas.Application.Services;

public sealed class ServicoDeTarefa : IServicoDeTarefa
{
    private readonly IRepositorioTarefa _repositorio;
    private readonly ILogger<ServicoDeTarefa> _logger;

    public ServicoDeTarefa(IRepositorioTarefa repositorio, ILogger<ServicoDeTarefa> logger)
    {
        _repositorio = repositorio;
        _logger = logger;
    }

    public async Task<TarefaRespostaDto> CriarAsync(CriarTarefaDto dto, CancellationToken ct = default)
    {
        _logger.LogInformation("Criando nova tarefa: {Titulo}", dto.Titulo);

        var tarefa = new TarefaItem(dto.Titulo, dto.Descricao, dto.DataVencimento, dto.Prioridade);
        var salva = await _repositorio.AdicionarAsync(tarefa, ct);

        _logger.LogInformation("Tarefa criada com Id: {Id}", salva.Id);
        return salva.ParaDto();
    }

    public async Task<TarefaRespostaDto?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(id, ct);
        return tarefa?.ParaDto();
    }

    public async Task<IReadOnlyList<TarefaRespostaDto>> ListarAsync(CancellationToken ct = default)
    {
        var tarefas = await _repositorio.ListarAsync(ct);
        return tarefas.Select(t => t.ParaDto()).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<TarefaRespostaDto>> FiltrarAsync(FiltroTarefaDto filtro, CancellationToken ct = default)
    {
        var tarefas = await _repositorio.FiltrarAsync(filtro.Situacao, filtro.Prioridade, filtro.DataVencimento, ct);
        return tarefas.Select(t => t.ParaDto()).ToList().AsReadOnly();
    }

    public async Task<TarefaRespostaDto> AtualizarAsync(int id, AtualizarTarefaDto dto, CancellationToken ct = default)
    {
        var tarefa = await ObterOuLancarAsync(id, ct);

        tarefa.AtualizarDetalhes(dto.Titulo, dto.Descricao, dto.DataVencimento, dto.Prioridade);
        await _repositorio.AtualizarAsync(tarefa, ct);

        _logger.LogInformation("Tarefa {Id} atualizada.", id);
        return tarefa.ParaDto();
    }

    public async Task RemoverAsync(int id, CancellationToken ct = default)
    {
        var tarefa = await ObterOuLancarAsync(id, ct);
        await _repositorio.RemoverAsync(tarefa, ct);

        _logger.LogInformation("Tarefa {Id} removida.", id);
    }

    public async Task<TarefaRespostaDto> AlterarSituacaoAsync(int id, bool concluir, CancellationToken ct = default)
    {
        var tarefa = await ObterOuLancarAsync(id, ct);

        if (concluir)
            tarefa.Concluir();
        else
            tarefa.ReabrirComoPendente();

        await _repositorio.AtualizarAsync(tarefa, ct);

        _logger.LogInformation("Situação da tarefa {Id} alterada para {Situacao}.", id, tarefa.Situacao);
        return tarefa.ParaDto();
    }

    private async Task<TarefaItem> ObterOuLancarAsync(int id, CancellationToken ct)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(id, ct);
        if (tarefa is null)
            throw new TarefaNaoEncontradaException(id);
        return tarefa;
    }
}

using AgendaTarefas.Application.DTOs;
using AgendaTarefas.Application.Interfaces;
using AgendaTarefas.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace AgendaTarefas.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class TarefasController : ControllerBase
{
    private readonly IServicoDeTarefa _servico;

    public TarefasController(IServicoDeTarefa servico)
    {
        _servico = servico;
    }

    /// <summary>Lista todas as tarefas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TarefaRespostaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        var tarefas = await _servico.ListarAsync(ct);
        return Ok(tarefas);
    }

    /// <summary>Filtra tarefas por situação, prioridade ou data de vencimento.</summary>
    [HttpGet("filtro")]
    [ProducesResponseType(typeof(IReadOnlyList<TarefaRespostaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Filtrar(
        [FromQuery] SituacaoTarefa? situacao,
        [FromQuery] PrioridadeTarefa? prioridade,
        [FromQuery] DateTime? dataVencimento,
        CancellationToken ct)
    {
        var filtro = new FiltroTarefaDto(situacao, prioridade, dataVencimento);
        var tarefas = await _servico.FiltrarAsync(filtro, ct);
        return Ok(tarefas);
    }

    /// <summary>Busca tarefa pelo Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TarefaRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct)
    {
        var tarefa = await _servico.ObterPorIdAsync(id, ct);
        return tarefa is null ? NotFound() : Ok(tarefa);
    }

    /// <summary>Cria uma nova tarefa.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TarefaRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Criar([FromBody] CriarTarefaDto dto, CancellationToken ct)
    {
        var criada = await _servico.CriarAsync(dto, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
    }

    /// <summary>Atualiza título, descrição, data de vencimento e prioridade de uma tarefa.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TarefaRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarTarefaDto dto, CancellationToken ct)
    {
        var atualizada = await _servico.AtualizarAsync(id, dto, ct);
        return Ok(atualizada);
    }

    /// <summary>Remove uma tarefa pelo Id.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        await _servico.RemoverAsync(id, ct);
        return NoContent();
    }

    /// <summary>Marca uma tarefa como concluída (concluir=true) ou a reabre como pendente (concluir=false).</summary>
    [HttpPatch("{id:int}/situacao")]
    [ProducesResponseType(typeof(TarefaRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AlterarSituacao(int id, [FromQuery] bool concluir, CancellationToken ct)
    {
        var alterada = await _servico.AlterarSituacaoAsync(id, concluir, ct);
        return Ok(alterada);
    }
}

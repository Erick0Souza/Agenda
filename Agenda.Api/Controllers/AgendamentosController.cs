using System.Security.Claims;
using Agenda.Api.Data;
using Agenda.Api.DTOs;
using Agenda.Api.Entities;
using Agenda.Api.Enums;
using Agenda.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Controllers;

[ApiController]
[Route("api/agendamentos")]
[Authorize]
public class AgendamentosController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AgendamentoService _service;

    public AgendamentosController(
        AppDbContext context,
        AgendamentoService service
    )
    {
        _context = context;
        _service = service;
    }

    [Authorize(Roles = "Cliente")]
    [HttpPost]
    public async Task<ActionResult<AgendamentoResponse>> Criar(
        AgendamentoCreateRequest request
    )
    {
        try
        {
            var resposta = await _service.CriarAsync(
                ObterUsuarioId(),
                request
            );

            return StatusCode(
                StatusCodes.Status201Created,
                resposta
            );
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(
                new { mensagem = exception.Message }
            );
        }
    }

    [HttpGet("meus")]
    public async Task<ActionResult<List<AgendamentoResponse>>> Meus()
    {
        var usuarioId = ObterUsuarioId();
        var role = User.FindFirstValue(ClaimTypes.Role);

        var query = ConsultaCompleta();

        if (string.Equals(
            role,
            PerfilUsuario.Cliente.ToString(),
            StringComparison.OrdinalIgnoreCase
        ))
        {
            query = query.Where(
                item => item.ClienteId == usuarioId
            );
        }
        else if (string.Equals(
            role,
            PerfilUsuario.Profissional.ToString(),
            StringComparison.OrdinalIgnoreCase
        ))
        {
            query = query.Where(
                item => item.ProfissionalId == usuarioId
            );
        }

        var itens = await query
            .OrderBy(item => item.Inicio)
            .ToListAsync();

        return Ok(
            itens.Select(AgendamentoService.ParaResponse)
        );
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<List<AgendamentoResponse>>> Todos()
    {
        var itens = await ConsultaCompleta()
            .OrderBy(item => item.Inicio)
            .ToListAsync();

        return Ok(
            itens.Select(AgendamentoService.ParaResponse)
        );
    }

    [Authorize(Roles = "Profissional,Admin")]
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AtualizarStatus(
        Guid id,
        AtualizarStatusRequest request
    )
    {
        if (
            !Enum.TryParse<StatusAgendamento>(
                request.Status,
                true,
                out var novoStatus
            )
            || novoStatus == StatusAgendamento.Agendado
        )
        {
            return BadRequest(
                new { mensagem = "Status inválido para esta ação." }
            );
        }

        var agendamento = await _context.Agendamentos.FindAsync(id);

        if (agendamento is null)
        {
            return NotFound(
                new { mensagem = "Agendamento não encontrado." }
            );
        }

        if (
            agendamento.Status == StatusAgendamento.Concluido
            || agendamento.Status == StatusAgendamento.Cancelado
        )
        {
            return BadRequest(
                new { mensagem = "Este agendamento já foi finalizado." }
            );
        }

        var role = User.FindFirstValue(ClaimTypes.Role);

        if (
            role == PerfilUsuario.Profissional.ToString()
            && agendamento.ProfissionalId != ObterUsuarioId()
        )
        {
            return Forbid();
        }

        agendamento.Status = novoStatus;
        agendamento.AtualizadoEm = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "Cliente,Admin")]
    [HttpPatch("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(Guid id)
    {
        var agendamento = await _context.Agendamentos.FindAsync(id);

        if (agendamento is null)
        {
            return NotFound(
                new { mensagem = "Agendamento não encontrado." }
            );
        }

        var role = User.FindFirstValue(ClaimTypes.Role);

        if (
            role == PerfilUsuario.Cliente.ToString()
            && agendamento.ClienteId != ObterUsuarioId()
        )
        {
            return Forbid();
        }

        if (agendamento.Status == StatusAgendamento.Concluido)
        {
            return BadRequest(
                new { mensagem = "Agendamento concluído não pode ser cancelado." }
            );
        }

        if (agendamento.Status == StatusAgendamento.Cancelado)
        {
            return BadRequest(
                new { mensagem = "O agendamento já está cancelado." }
            );
        }

        agendamento.Status = StatusAgendamento.Cancelado;
        agendamento.AtualizadoEm = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    private IQueryable<Agendamento> ConsultaCompleta()
    {
        return _context.Agendamentos
            .AsNoTracking()
            .Include(item => item.Cliente)
            .Include(item => item.Profissional)
            .Include(item => item.Servico);
    }

    private Guid ObterUsuarioId()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(valor, out var usuarioId))
        {
            throw new UnauthorizedAccessException(
                "Usuário autenticado inválido."
            );
        }

        return usuarioId;
    }
}

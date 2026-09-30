using Agenda.Api.Data;
using Agenda.Api.DTOs;
using Agenda.Api.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Controllers;

[ApiController]
[Route("api/servicos")]
[Authorize]
public class ServicosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ServicosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ServicoResponse>>> Listar(
        [FromQuery] bool incluirInativos = false
    )
    {
        var query = _context.Servicos
            .AsNoTracking()
            .AsQueryable();

        if (!incluirInativos || !User.IsInRole("Admin"))
        {
            query = query.Where(servico => servico.Ativo);
        }

        var servicos = await query
            .OrderBy(servico => servico.Nome)
            .Select(servico => new ServicoResponse
            {
                Id = servico.Id,
                Nome = servico.Nome,
                Descricao = servico.Descricao,
                DuracaoMinutos = servico.DuracaoMinutos,
                Preco = servico.Preco,
                Ativo = servico.Ativo
            })
            .ToListAsync();

        return Ok(servicos);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ServicoResponse>> Criar(
        ServicoCreateRequest request
    )
    {
        var servico = new Servico
        {
            Nome = request.Nome.Trim(),
            Descricao = request.Descricao.Trim(),
            DuracaoMinutos = request.DuracaoMinutos,
            Preco = request.Preco,
            Ativo = true,
            CriadoEm = DateTimeOffset.UtcNow
        };

        _context.Servicos.Add(servico);
        await _context.SaveChangesAsync();

        return StatusCode(
            StatusCodes.Status201Created,
            ParaResponse(servico)
        );
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ServicoResponse>> Editar(
        Guid id,
        ServicoCreateRequest request
    )
    {
        var servico = await _context.Servicos.FindAsync(id);

        if (servico is null)
        {
            return NotFound(
                new { mensagem = "Serviço não encontrado." }
            );
        }

        servico.Nome = request.Nome.Trim();
        servico.Descricao = request.Descricao.Trim();
        servico.DuracaoMinutos = request.DuracaoMinutos;
        servico.Preco = request.Preco;
        servico.AtualizadoEm = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(ParaResponse(servico));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:guid}/ativo")]
    public async Task<ActionResult<ServicoResponse>> AlterarAtivo(Guid id)
    {
        var servico = await _context.Servicos.FindAsync(id);

        if (servico is null)
        {
            return NotFound(
                new { mensagem = "Serviço não encontrado." }
            );
        }

        servico.Ativo = !servico.Ativo;
        servico.AtualizadoEm = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(ParaResponse(servico));
    }

    private static ServicoResponse ParaResponse(Servico servico)
    {
        return new ServicoResponse
        {
            Id = servico.Id,
            Nome = servico.Nome,
            Descricao = servico.Descricao,
            DuracaoMinutos = servico.DuracaoMinutos,
            Preco = servico.Preco,
            Ativo = servico.Ativo
        };
    }
}

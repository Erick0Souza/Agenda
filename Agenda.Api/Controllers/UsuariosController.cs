using System.Security.Claims;
using Agenda.Api.Data;
using Agenda.Api.DTOs;
using Agenda.Api.Entities;
using Agenda.Api.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = "Admin")]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsuariosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<UsuarioResponse>>> Listar()
    {
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .OrderBy(usuario => usuario.Nome)
            .Select(usuario => new UsuarioResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Perfil = usuario.Perfil.ToString(),
                Ativo = usuario.Ativo
            })
            .ToListAsync();

        return Ok(usuarios);
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioResponse>> Criar(
        UsuarioAdminCreateRequest request
    )
    {
        if (!Enum.TryParse<PerfilUsuario>(
            request.Perfil,
            true,
            out var perfil
        ))
        {
            return BadRequest(
                new { mensagem = "Perfil inválido." }
            );
        }

        var email = request.Email.Trim().ToLowerInvariant();

        var existe = await _context.Usuarios.AnyAsync(
            usuario => usuario.Email == email
        );

        if (existe)
        {
            return Conflict(
                new { mensagem = "E-mail já cadastrado." }
            );
        }

        var usuario = new Usuario
        {
            Nome = request.Nome.Trim(),
            Email = email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha),
            Perfil = perfil,
            Ativo = true,
            CriadoEm = DateTimeOffset.UtcNow
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return StatusCode(
            StatusCodes.Status201Created,
            ParaResponse(usuario)
        );
    }

    [HttpPatch("{id:guid}/ativo")]
    public async Task<ActionResult<UsuarioResponse>> AlterarAtivo(Guid id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario is null)
        {
            return NotFound(
                new { mensagem = "Usuário não encontrado." }
            );
        }

        var atualTexto = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (
            Guid.TryParse(atualTexto, out var atualId)
            && atualId == usuario.Id
            && usuario.Ativo
        )
        {
            return BadRequest(
                new { mensagem = "Você não pode desativar o próprio usuário." }
            );
        }

        usuario.Ativo = !usuario.Ativo;
        usuario.AtualizadoEm = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(ParaResponse(usuario));
    }

    private static UsuarioResponse ParaResponse(Usuario usuario)
    {
        return new UsuarioResponse
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfil = usuario.Perfil.ToString(),
            Ativo = usuario.Ativo
        };
    }
}

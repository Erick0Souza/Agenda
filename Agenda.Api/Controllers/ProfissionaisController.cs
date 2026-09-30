using Agenda.Api.Data;
using Agenda.Api.DTOs;
using Agenda.Api.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Controllers;

[ApiController]
[Route("api/profissionais")]
[Authorize]
public class ProfissionaisController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProfissionaisController(
        AppDbContext context
    )
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<UsuarioResponse>>> Listar()
    {
        var profissionais =
            await _context.Usuarios
                .AsNoTracking()
                .Where(
                    usuario =>
                        usuario.Ativo
                        && usuario.Perfil
                            == PerfilUsuario.Profissional
                )
                .OrderBy(usuario => usuario.Nome)
                .Select(
                    usuario =>
                        new UsuarioResponse
                        {
                            Id = usuario.Id,
                            Nome = usuario.Nome,
                            Email = usuario.Email,
                            Perfil =
                                usuario.Perfil.ToString(),
                            Ativo = usuario.Ativo
                        }
                )
                .ToListAsync();

        return Ok(profissionais);
    }
}

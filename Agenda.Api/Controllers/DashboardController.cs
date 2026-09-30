using Agenda.Api.Data;
using Agenda.Api.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "Admin")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(
        AppDbContext context
    )
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Obter()
    {
        var totalUsuarios =
            await _context.Usuarios.CountAsync();

        var profissionais =
            await _context.Usuarios.CountAsync(
                usuario =>
                    usuario.Perfil
                        == PerfilUsuario.Profissional
            );

        var clientes =
            await _context.Usuarios.CountAsync(
                usuario =>
                    usuario.Perfil
                        == PerfilUsuario.Cliente
            );

        var servicos =
            await _context.Servicos.CountAsync(
                servico =>
                    servico.Ativo
            );

        var agendamentos =
            await _context.Agendamentos.CountAsync();

        var futuros =
            await _context.Agendamentos.CountAsync(
                agendamento =>
                    agendamento.Inicio
                        >= DateTimeOffset.UtcNow
                    && agendamento.Status
                        != StatusAgendamento.Cancelado
            );

        return Ok(
            new
            {
                totalUsuarios,
                profissionais,
                clientes,
                servicos,
                agendamentos,
                futuros
            }
        );
    }
}

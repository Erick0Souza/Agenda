using Agenda.Api.DTOs.Auth;
using Agenda.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(
        AuthService authService
    )
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(
        RegisterRequest request
    )
    {
        try
        {
            var resposta =
                await _authService
                    .RegistrarAsync(
                        request
                    );

            return StatusCode(
                StatusCodes.Status201Created,
                resposta
            );
        }
        catch (
            InvalidOperationException exception
        )
        {
            return Conflict(
                new
                {
                    mensagem =
                        exception.Message
                }
            );
        }
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(
        LoginRequest request
    )
    {
        try
        {
            return Ok(
                await _authService
                    .LoginAsync(
                        request
                    )
            );
        }
        catch (
            UnauthorizedAccessException exception
        )
        {
            return Unauthorized(
                new
                {
                    mensagem =
                        exception.Message
                }
            );
        }
    }
}

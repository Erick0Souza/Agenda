using Agenda.Api.Data;
using Agenda.Api.DTOs.Auth;
using Agenda.Api.Entities;
using Agenda.Api.Enums;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;

    public AuthService(
        AppDbContext context,
        JwtService jwtService
    )
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<AuthResponse> RegistrarAsync(
        RegisterRequest request
    )
    {
        var email =
            request.Email
                .Trim()
                .ToLowerInvariant();

        var existe =
            await _context.Usuarios
                .AnyAsync(
                    usuario =>
                        usuario.Email == email
                );

        if (existe)
        {
            throw new InvalidOperationException(
                "Já existe um usuário com este e-mail."
            );
        }

        var usuario =
            new Usuario
            {
                Nome = request.Nome.Trim(),
                Email = email,
                SenhaHash =
                    BCrypt.Net.BCrypt.HashPassword(
                        request.Senha
                    ),
                Perfil = PerfilUsuario.Cliente,
                Ativo = true,
                CriadoEm = DateTimeOffset.UtcNow
            };

        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync();

        return CriarResposta(usuario);
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request
    )
    {
        var email =
            request.Email
                .Trim()
                .ToLowerInvariant();

        var usuario =
            await _context.Usuarios
                .FirstOrDefaultAsync(
                    item =>
                        item.Email == email
                );

        if (
            usuario is null
            || !usuario.Ativo
            || !BCrypt.Net.BCrypt.Verify(
                request.Senha,
                usuario.SenhaHash
            )
        )
        {
            throw new UnauthorizedAccessException(
                "E-mail ou senha inválidos."
            );
        }

        return CriarResposta(usuario);
    }

    private AuthResponse CriarResposta(
        Usuario usuario
    )
    {
        var (
            token,
            expiraEm
        ) =
            _jwtService.GerarToken(
                usuario
            );

        return new AuthResponse
        {
            Token = token,
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfil = usuario.Perfil.ToString(),
            ExpiraEm = expiraEm
        };
    }
}

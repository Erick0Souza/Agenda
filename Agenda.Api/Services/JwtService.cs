using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Agenda.Api.Entities;
using Microsoft.IdentityModel.Tokens;

namespace Agenda.Api.Services;

public class JwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(
        IConfiguration configuration
    )
    {
        _configuration = configuration;
    }

    public (
        string Token,
        DateTimeOffset ExpiraEm
    ) GerarToken(
        Usuario usuario
    )
    {
        var issuer =
            _configuration["Jwt:Issuer"]
            ?? "Agenda.Api";

        var audience =
            _configuration["Jwt:Audience"]
            ?? "Agenda.Frontend";

        var secret =
            _configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException(
                "Jwt:Secret não configurado."
            );

        var expiraEm =
            DateTimeOffset.UtcNow
                .AddHours(4);

        var claims =
            new List<Claim>
            {
                new(
                    ClaimTypes.NameIdentifier,
                    usuario.Id.ToString()
                ),
                new(
                    ClaimTypes.Name,
                    usuario.Nome
                ),
                new(
                    ClaimTypes.Email,
                    usuario.Email
                ),
                new(
                    ClaimTypes.Role,
                    usuario.Perfil.ToString()
                )
            };

        var key =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    secret
                )
            );

        var credentials =
            new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

        var token =
            new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiraEm.UtcDateTime,
                signingCredentials: credentials
            );

        return (
            new JwtSecurityTokenHandler()
                .WriteToken(token),
            expiraEm
        );
    }
}

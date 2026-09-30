namespace Agenda.Api.DTOs.Auth;

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;

    public Guid UsuarioId { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Perfil { get; set; } = string.Empty;

    public DateTimeOffset ExpiraEm { get; set; }
}

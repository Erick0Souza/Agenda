using Agenda.Api.Enums;

namespace Agenda.Api.Entities;

public class Usuario
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string SenhaHash { get; set; } = string.Empty;

    public PerfilUsuario Perfil { get; set; } = PerfilUsuario.Cliente;

    public bool Ativo { get; set; } = true;

    public DateTimeOffset CriadoEm { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? AtualizadoEm { get; set; }

    public ICollection<Agendamento> AgendamentosComoCliente { get; set; } =
        new List<Agendamento>();

    public ICollection<Agendamento> AgendamentosComoProfissional { get; set; } =
        new List<Agendamento>();
}

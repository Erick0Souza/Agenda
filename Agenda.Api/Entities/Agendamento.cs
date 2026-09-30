using Agenda.Api.Enums;

namespace Agenda.Api.Entities;

public class Agendamento
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ClienteId { get; set; }

    public Usuario Cliente { get; set; } = null!;

    public Guid ProfissionalId { get; set; }

    public Usuario Profissional { get; set; } = null!;

    public Guid ServicoId { get; set; }

    public Servico Servico { get; set; } = null!;

    public DateTimeOffset Inicio { get; set; }

    public DateTimeOffset Fim { get; set; }

    public StatusAgendamento Status { get; set; } =
        StatusAgendamento.Agendado;

    public string? Observacoes { get; set; }

    public DateTimeOffset CriadoEm { get; set; } =
        DateTimeOffset.UtcNow;

    public DateTimeOffset? AtualizadoEm { get; set; }
}

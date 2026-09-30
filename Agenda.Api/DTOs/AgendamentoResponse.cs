namespace Agenda.Api.DTOs;

public class AgendamentoResponse
{
    public Guid Id { get; set; }

    public Guid ClienteId { get; set; }

    public string ClienteNome { get; set; } = string.Empty;

    public Guid ProfissionalId { get; set; }

    public string ProfissionalNome { get; set; } = string.Empty;

    public Guid ServicoId { get; set; }

    public string ServicoNome { get; set; } = string.Empty;

    public DateTimeOffset Inicio { get; set; }

    public DateTimeOffset Fim { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? Observacoes { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace Agenda.Api.DTOs;

public class AgendamentoCreateRequest
{
    [Required]
    public Guid ProfissionalId { get; set; }

    [Required]
    public Guid ServicoId { get; set; }

    [Required]
    public DateTimeOffset Inicio { get; set; }

    [StringLength(500)]
    public string? Observacoes { get; set; }
}

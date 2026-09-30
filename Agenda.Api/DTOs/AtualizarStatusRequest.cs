using System.ComponentModel.DataAnnotations;

namespace Agenda.Api.DTOs;

public class AtualizarStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}

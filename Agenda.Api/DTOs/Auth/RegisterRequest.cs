using System.ComponentModel.DataAnnotations;

namespace Agenda.Api.DTOs.Auth;

public class RegisterRequest
{
    [Required]
    [StringLength(120, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Senha { get; set; } = string.Empty;
}

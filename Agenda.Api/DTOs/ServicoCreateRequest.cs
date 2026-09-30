using System.ComponentModel.DataAnnotations;

namespace Agenda.Api.DTOs;

public class ServicoCreateRequest
{
    [Required]
    [StringLength(120, MinimumLength = 2)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500)]
    public string Descricao { get; set; } = string.Empty;

    [Range(5, 480)]
    public int DuracaoMinutos { get; set; }

    [Range(typeof(decimal), "0.01", "999999.99")]
    public decimal Preco { get; set; }
}

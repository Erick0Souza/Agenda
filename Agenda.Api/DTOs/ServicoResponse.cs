namespace Agenda.Api.DTOs;

public class ServicoResponse
{
    public Guid Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public int DuracaoMinutos { get; set; }

    public decimal Preco { get; set; }

    public bool Ativo { get; set; }
}

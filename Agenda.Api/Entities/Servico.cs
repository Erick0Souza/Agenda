namespace Agenda.Api.Entities;

public class Servico
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public int DuracaoMinutos { get; set; }

    public decimal Preco { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTimeOffset CriadoEm { get; set; } =
        DateTimeOffset.UtcNow;

    public DateTimeOffset? AtualizadoEm { get; set; }

    public ICollection<Agendamento> Agendamentos { get; set; } =
        new List<Agendamento>();
}
using Agenda.Api.Enums;
using Agenda.Api.Services;

namespace Agenda.Tests;

public class DomainTests
{
    [Fact]
    public void CalcularFim_DeveSomarDuracaoDoServico()
    {
        var inicio = new DateTimeOffset(
            2026,
            10,
            1,
            14,
            0,
            0,
            TimeSpan.Zero
        );

        var fim = AgendamentoService.CalcularFim(
            inicio,
            60
        );

        Assert.Equal(
            inicio.AddHours(1),
            fim
        );
    }

    [Fact]
    public void CalcularFim_DeveRejeitarDuracaoZero()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => AgendamentoService.CalcularFim(
                DateTimeOffset.UtcNow,
                0
            )
        );
    }

    [Fact]
    public void PerfisEsperados_DevemExistir()
    {
        Assert.Equal("Admin", PerfilUsuario.Admin.ToString());
        Assert.Equal("Profissional", PerfilUsuario.Profissional.ToString());
        Assert.Equal("Cliente", PerfilUsuario.Cliente.ToString());
    }

    [Fact]
    public void StatusEsperados_DevemExistir()
    {
        Assert.Equal("Agendado", StatusAgendamento.Agendado.ToString());
        Assert.Equal("Confirmado", StatusAgendamento.Confirmado.ToString());
        Assert.Equal("Concluido", StatusAgendamento.Concluido.ToString());
        Assert.Equal("Cancelado", StatusAgendamento.Cancelado.ToString());
    }
}

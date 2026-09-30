using Agenda.Api.Enums;

namespace Agenda.Tests;

public class EnumsTests
{
    [Fact]
    public void PerfilCliente_DeveExistir()
    {
        Assert.Equal(
            "Cliente",
            PerfilUsuario.Cliente.ToString()
        );
    }

    [Fact]
    public void StatusAgendado_DeveExistir()
    {
        Assert.Equal(
            "Agendado",
            StatusAgendamento.Agendado.ToString()
        );
    }
}

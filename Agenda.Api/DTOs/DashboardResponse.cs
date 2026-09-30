namespace Agenda.Api.DTOs;

public class DashboardResponse
{
    public List<DashboardItemResponse> Itens { get; set; } = [];
}

public class DashboardItemResponse
{
    public string Titulo { get; set; } = string.Empty;

    public string Valor { get; set; } = string.Empty;
}

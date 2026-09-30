using Agenda.Api.Data;
using Agenda.Api.DTOs;
using Agenda.Api.Entities;
using Agenda.Api.Enums;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Services;

public class AgendamentoService
{
    private readonly AppDbContext _context;

    public AgendamentoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AgendamentoResponse> CriarAsync(
        Guid clienteId,
        AgendamentoCreateRequest request
    )
    {
        var cliente = await _context.Usuarios.FirstOrDefaultAsync(
            usuario =>
                usuario.Id == clienteId
                && usuario.Ativo
                && usuario.Perfil == PerfilUsuario.Cliente
        ) ?? throw new InvalidOperationException(
            "Cliente não encontrado ou inativo."
        );

        var profissional = await _context.Usuarios.FirstOrDefaultAsync(
            usuario =>
                usuario.Id == request.ProfissionalId
                && usuario.Ativo
                && usuario.Perfil == PerfilUsuario.Profissional
        ) ?? throw new InvalidOperationException(
            "Profissional não encontrado ou inativo."
        );

        var servico = await _context.Servicos.FirstOrDefaultAsync(
            item => item.Id == request.ServicoId && item.Ativo
        ) ?? throw new InvalidOperationException(
            "Serviço não encontrado ou inativo."
        );

        if (request.Inicio <= DateTimeOffset.UtcNow.AddMinutes(2))
        {
            throw new InvalidOperationException(
                "Escolha um horário futuro."
            );
        }

        var fim = CalcularFim(
            request.Inicio,
            servico.DuracaoMinutos
        );

        var existeConflito = await _context.Agendamentos.AnyAsync(
            agendamento =>
                agendamento.ProfissionalId == profissional.Id
                && agendamento.Status != StatusAgendamento.Cancelado
                && request.Inicio < agendamento.Fim
                && fim > agendamento.Inicio
        );

        if (existeConflito)
        {
            throw new InvalidOperationException(
                "O profissional já possui um agendamento nesse intervalo."
            );
        }

        var agendamento = new Agendamento
        {
            ClienteId = cliente.Id,
            ProfissionalId = profissional.Id,
            ServicoId = servico.Id,
            Inicio = request.Inicio,
            Fim = fim,
            Status = StatusAgendamento.Agendado,
            Observacoes = string.IsNullOrWhiteSpace(request.Observacoes)
                ? null
                : request.Observacoes.Trim(),
            CriadoEm = DateTimeOffset.UtcNow
        };

        _context.Agendamentos.Add(agendamento);
        await _context.SaveChangesAsync();

        agendamento.Cliente = cliente;
        agendamento.Profissional = profissional;
        agendamento.Servico = servico;

        return ParaResponse(agendamento);
    }

    public static DateTimeOffset CalcularFim(
        DateTimeOffset inicio,
        int duracaoMinutos
    )
    {
        if (duracaoMinutos <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(duracaoMinutos)
            );
        }

        return inicio.AddMinutes(duracaoMinutos);
    }

    public static AgendamentoResponse ParaResponse(
        Agendamento agendamento
    )
    {
        return new AgendamentoResponse
        {
            Id = agendamento.Id,
            ClienteId = agendamento.ClienteId,
            ClienteNome = agendamento.Cliente.Nome,
            ProfissionalId = agendamento.ProfissionalId,
            ProfissionalNome = agendamento.Profissional.Nome,
            ServicoId = agendamento.ServicoId,
            ServicoNome = agendamento.Servico.Nome,
            Inicio = agendamento.Inicio,
            Fim = agendamento.Fim,
            Status = agendamento.Status.ToString(),
            Observacoes = agendamento.Observacoes
        };
    }
}

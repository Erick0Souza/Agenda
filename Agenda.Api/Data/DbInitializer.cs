using Agenda.Api.Entities;
using Agenda.Api.Enums;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Data;

public static class DbInitializer
{
    public static async Task InicializarAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration
    )
    {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await GarantirBancoDisponivelAsync(context);

        await GarantirUsuarioAsync(
            context,
            configuration["Seed:Admin:Nome"] ?? "Administrador",
            configuration["Seed:Admin:Email"] ?? "admin@agenda.local",
            configuration["Seed:Admin:Senha"] ?? "Admin@123",
            PerfilUsuario.Admin
        );

        await GarantirUsuarioAsync(
            context,
            configuration["Seed:Profissional:Nome"] ?? "Profissional Demonstração",
            configuration["Seed:Profissional:Email"] ?? "profissional@agenda.local",
            configuration["Seed:Profissional:Senha"] ?? "Prof@123",
            PerfilUsuario.Profissional
        );

        await GarantirUsuarioAsync(
            context,
            configuration["Seed:Cliente:Nome"] ?? "Cliente Demonstração",
            configuration["Seed:Cliente:Email"] ?? "cliente@agenda.local",
            configuration["Seed:Cliente:Senha"] ?? "Cliente@123",
            PerfilUsuario.Cliente
        );

        if (!await context.Servicos.AnyAsync())
        {
            context.Servicos.AddRange(
                new Servico
                {
                    Nome = "Avaliação Inicial",
                    Descricao = "Primeiro atendimento para entender a necessidade e definir o melhor serviço.",
                    DuracaoMinutos = 30,
                    Preco = 80.00m,
                    Ativo = true
                },
                new Servico
                {
                    Nome = "Atendimento Essencial",
                    Descricao = "Atendimento objetivo para demandas rápidas e rotineiras.",
                    DuracaoMinutos = 30,
                    Preco = 65.00m,
                    Ativo = true
                },
                new Servico
                {
                    Nome = "Atendimento Completo",
                    Descricao = "Sessão completa com tempo ampliado para demandas que exigem mais atenção.",
                    DuracaoMinutos = 60,
                    Preco = 120.00m,
                    Ativo = true
                },
                new Servico
                {
                    Nome = "Retorno / Acompanhamento",
                    Descricao = "Retorno breve para acompanhar um atendimento realizado anteriormente.",
                    DuracaoMinutos = 20,
                    Preco = 45.00m,
                    Ativo = true
                },
                new Servico
                {
                    Nome = "Consultoria Express",
                    Descricao = "Atendimento rápido para dúvidas específicas e orientação pontual.",
                    DuracaoMinutos = 25,
                    Preco = 55.00m,
                    Ativo = true
                },
                new Servico
                {
                    Nome = "Atendimento Premium",
                    Descricao = "Atendimento prolongado para casos que exigem análise detalhada e acompanhamento completo.",
                    DuracaoMinutos = 90,
                    Preco = 180.00m,
                    Ativo = true
                }
            );

            await context.SaveChangesAsync();
        }
    }

    private static async Task GarantirBancoDisponivelAsync(
        AppDbContext context
    )
    {
        const int tentativas = 12;

        for (var tentativa = 1; tentativa <= tentativas; tentativa++)
        {
            try
            {
                await context.Database.EnsureCreatedAsync();
                return;
            }
            catch when (tentativa < tentativas)
            {
                await Task.Delay(TimeSpan.FromSeconds(2));
            }
        }
    }

    private static async Task GarantirUsuarioAsync(
        AppDbContext context,
        string nome,
        string email,
        string senha,
        PerfilUsuario perfil
    )
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();

        var existe = await context.Usuarios.AnyAsync(
            usuario => usuario.Email == emailNormalizado
        );

        if (existe)
        {
            return;
        }

        context.Usuarios.Add(
            new Usuario
            {
                Nome = nome.Trim(),
                Email = emailNormalizado,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(senha),
                Perfil = perfil,
                Ativo = true,
                CriadoEm = DateTimeOffset.UtcNow
            }
        );

        await context.SaveChangesAsync();
    }
}

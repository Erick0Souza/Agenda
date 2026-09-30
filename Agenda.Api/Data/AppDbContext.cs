using Agenda.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options
    ) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Servico> Servicos => Set<Servico>();

    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder
    )
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("usuarios");

            entity.HasKey(usuario => usuario.Id);

            entity.Property(usuario => usuario.Nome)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(usuario => usuario.Email)
                .IsRequired()
                .HasMaxLength(180);

            entity.HasIndex(usuario => usuario.Email)
                .IsUnique();

            entity.Property(usuario => usuario.SenhaHash)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(usuario => usuario.Perfil)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(usuario => usuario.Ativo)
                .IsRequired();

            entity.Property(usuario => usuario.CriadoEm)
                .IsRequired();
        });

        modelBuilder.Entity<Servico>(entity =>
        {
            entity.ToTable("servicos");

            entity.HasKey(servico => servico.Id);

            entity.Property(servico => servico.Nome)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(servico => servico.Descricao)
                .HasMaxLength(500);

            entity.Property(servico => servico.DuracaoMinutos)
                .IsRequired();

            entity.Property(servico => servico.Preco)
                .HasPrecision(12, 2)
                .IsRequired();

            entity.Property(servico => servico.Ativo)
                .IsRequired();
        });

        modelBuilder.Entity<Agendamento>(entity =>
        {
            entity.ToTable("agendamentos");

            entity.HasKey(agendamento => agendamento.Id);

            entity.Property(agendamento => agendamento.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(agendamento => agendamento.Observacoes)
                .HasMaxLength(500);

            entity.HasIndex(agendamento => agendamento.Inicio);

            entity.HasIndex(
                agendamento => new
                {
                    agendamento.ProfissionalId,
                    agendamento.Inicio
                }
            );

            entity.HasOne(agendamento => agendamento.Cliente)
                .WithMany(usuario => usuario.AgendamentosComoCliente)
                .HasForeignKey(agendamento => agendamento.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(agendamento => agendamento.Profissional)
                .WithMany(usuario => usuario.AgendamentosComoProfissional)
                .HasForeignKey(agendamento => agendamento.ProfissionalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(agendamento => agendamento.Servico)
                .WithMany(servico => servico.Agendamentos)
                .HasForeignKey(agendamento => agendamento.ServicoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

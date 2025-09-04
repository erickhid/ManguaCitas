using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Models.TablasGeneradas;

public partial class BdtrabajoSocialContext : DbContext
{
    public BdtrabajoSocialContext(DbContextOptions<BdtrabajoSocialContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CoberturasEncamamiento> CoberturasEncamamientos { get; set; }

    public virtual DbSet<CohortePaciente> CohortePacientes { get; set; }

    public virtual DbSet<LogCargaMedica> LogCargaMedicas { get; set; }

    public virtual DbSet<Medico> Medicos { get; set; }

    public virtual DbSet<ReasignacionesTemporale> ReasignacionesTemporales { get; set; }

    public DbSet<MedicoAusencia> MedicoAusencias { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurar la relación entre MedicoAusencia y Medico
        modelBuilder.Entity<MedicoAusencia>()
            .HasOne(ma => ma.Medico)  // MedicoAusencia tiene una relación con Medico
            .WithMany()  // Si un médico puede tener varias ausencias
            .HasForeignKey(ma => ma.IdMedico);  // La clave foránea en MedicoAusencia

        modelBuilder.Entity<CoberturasEncamamiento>(entity =>
        {
            entity.HasKey(e => e.IdCobertura).HasName("PK__Cobertur__1D5BFBDCDA8865D5");

            entity.Property(e => e.FechaCrea).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<CohortePaciente>(entity =>
        {
            entity.HasKey(e => e.IdCohortePaciente).HasName("PK__CohorteP__88AEE26D9DB99C35");

            entity.Property(e => e.FechaAsignacion).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<LogCargaMedica>(entity =>
        {
            entity.HasKey(e => e.IdLog).HasName("PK__LogCarga__0C54DBC679A892FE");

            entity.Property(e => e.Fecha).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Medico>(entity =>
        {
            entity.HasKey(e => e.IdMedico).HasName("PK__Medicos__C326E652B64E99D5");

            entity.Property(e => e.FechaCrea).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<ReasignacionesTemporale>(entity =>
        {
            entity.HasKey(e => e.IdReasignacion).HasName("PK__Reasigna__654160B536F02FE5");

            entity.Property(e => e.FechaReasignacion).HasDefaultValueSql("(getdate())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

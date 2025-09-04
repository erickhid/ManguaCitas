using System;
using System.Collections.Generic;
using ManguaCitas.Models.AdminUsuarios;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Data.AdminUsuarios;

public partial class AdminUsuarios : DbContext
{
    public AdminUsuarios()
    {
    }

    public AdminUsuarios(DbContextOptions<AdminUsuarios> options)
        : base(options)
    {
    }

    public virtual DbSet<Bdacceso> Bdaccesos { get; set; }

    public virtual DbSet<LogEbd> LogEbds { get; set; }

    public virtual DbSet<Perfil> Perfils { get; set; }

    public virtual DbSet<Uactividad> Uactividads { get; set; }

    public virtual DbSet<UbicacionAplicacion> UbicacionAplicacions { get; set; }

    public virtual DbSet<Unidad> Unidads { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<VUsuario> VUsuarios { get; set; }

    public virtual DbSet<VUsuarioEditar> VUsuarioEditars { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bdacceso>(entity =>
        {
            entity.HasKey(e => e.IdBdacceso);

            entity.ToTable("BDAcceso");

            entity.Property(e => e.IdBdacceso).HasColumnName("IdBDAcceso");
            entity.Property(e => e.Bdname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("BDName");
        });

        modelBuilder.Entity<LogEbd>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("logEBD");

            entity.Property(e => e.Error).HasColumnType("text");
            entity.Property(e => e.ErrorMsg).HasColumnType("text");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdUsuario)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pagina)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Perfil>(entity =>
        {
            entity.HasKey(e => e.IdPerfil);

            entity.ToTable("Perfil");

            entity.Property(e => e.NomPerfil)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Uactividad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_UActividad_1");

            entity.ToTable("UActividad");

            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ip)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<UbicacionAplicacion>(entity =>
        {
            entity.HasKey(e => e.IdUbicacion).HasName("PK__Ubicacio__778CAB1DE57BE4BD");

            entity.ToTable("UbicacionAplicacion");

            entity.Property(e => e.NombreUbicacion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VersionAplicacion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Unidad>(entity =>
        {
            entity.HasKey(e => e.IdUnidad);

            entity.ToTable("Unidad");

            entity.Property(e => e.AtiendePacientes)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.NomUnidad).HasMaxLength(150);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario");

            entity.Property(e => e.EsDoctor)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Estatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IdBdacceso).HasColumnName("IdBDAcceso");
            entity.Property(e => e.NomUsuario).HasMaxLength(50);
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VUsuario>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Usuario");

            entity.Property(e => e.Bdname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("BDName");
            entity.Property(e => e.EsDoctor)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Estatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NomPerfil)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NomUnidad).HasMaxLength(150);
            entity.Property(e => e.NomUsuario).HasMaxLength(50);
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VUsuarioEditar>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_UsuarioEditar");

            entity.Property(e => e.EsDoctor)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.IdBdacceso).HasColumnName("IdBDAcceso");
            entity.Property(e => e.NomUsuario).HasMaxLength(50);
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using System;
using System.Collections.Generic;
using ManguaCitas.Models;
using ManguaCitas.Models.TablasGeneradas;
using ManguaCitas.Models.TrabajoSocial;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Data.TrabajoSocial;

public partial class TrabajoSocialContext : DbContext
{
    public TrabajoSocialContext()
    {
    }

    public TrabajoSocialContext(DbContextOptions<TrabajoSocialContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CitasFechasNodisponible> CitasFechasNodisponibles { get; set; }

    public virtual DbSet<CitasFeriado> CitasFeriados { get; set; }

    public virtual DbSet<GrupoCircuito> GrupoCircuitos { get; set; }

    public virtual DbSet<HorarioCitasLaboratorio> HorarioCitasLaboratorios { get; set; }

    public virtual DbSet<HorariosJornadaCita> HorariosJornadaCitas { get; set; }

    public virtual DbSet<LogEbd> LogEbds { get; set; }

    public virtual DbSet<LogSy> LogSys { get; set; }

    public virtual DbSet<PacBasalesPersonasdx> PacBasalesPersonasdxes { get; set; }

    public virtual DbSet<PacBasalesProbidentificado> PacBasalesProbidentificados { get; set; }

    public virtual DbSet<PacBasalesT> PacBasalesTs { get; set; }

    public virtual DbSet<PacCircuitoAdherencium> PacCircuitoAdherencia { get; set; }

    public virtual DbSet<PacCita> PacCitas { get; set; }

    public virtual DbSet<PacCitasBk> PacCitasBks { get; set; }

    public virtual DbSet<PacCitasPediatrium> PacCitasPediatria { get; set; }

    public virtual DbSet<PacCitaslaboratorio> PacCitaslaboratorios { get; set; }

    public virtual DbSet<PacClinica> PacClinicas { get; set; }

    public virtual DbSet<PacCondicionesServicio> PacCondicionesServicios { get; set; }

    public virtual DbSet<PacCondicionesTipoconstruccion> PacCondicionesTipoconstruccions { get; set; }

    public virtual DbSet<PacCondicionesTipoviviendum> PacCondicionesTipovivienda { get; set; }

    public virtual DbSet<PacCondicionesviviendum> PacCondicionesvivienda { get; set; }

    public virtual DbSet<PacConocedx> PacConocedxes { get; set; }

    public virtual DbSet<PacCoordinacione> PacCoordinaciones { get; set; }

    public virtual DbSet<PacDepartamento> PacDepartamentos { get; set; }

    public virtual DbSet<PacGrupofamiliar> PacGrupofamiliars { get; set; }

    public virtual DbSet<PacGrupofamiliarTemp> PacGrupofamiliarTemps { get; set; }

    public virtual DbSet<PacHistoricoDireccion> PacHistoricoDireccions { get; set; }

    public virtual DbSet<PacHistoricoTelefono> PacHistoricoTelefonos { get; set; }

    public virtual DbSet<PacIngreso> PacIngresos { get; set; }

    public virtual DbSet<PacJornadum> PacJornada { get; set; }

    public virtual DbSet<PacMunicipio> PacMunicipios { get; set; }

    public virtual DbSet<PacNiveleducativo> PacNiveleducativos { get; set; }

    public virtual DbSet<PacPacienteMedico> PacPacienteMedicos { get; set; }

    public virtual DbSet<PacPacientesT> PacPacientesTs { get; set; }

    public virtual DbSet<PacPai> PacPais { get; set; }

    public virtual DbSet<PacPersonasdx> PacPersonasdxes { get; set; }

    public virtual DbSet<PacPerteneceTelefono> PacPerteneceTelefonos { get; set; }

    public virtual DbSet<PacProbidentificado> PacProbidentificados { get; set; }

    public virtual DbSet<PacRelIntrafamiliare> PacRelIntrafamiliares { get; set; }

    public virtual DbSet<PacServicio> PacServicios { get; set; }

    public virtual DbSet<PacSituacionlaboral> PacSituacionlaborals { get; set; }

    public virtual DbSet<PacTipoRelacion> PacTipoRelacions { get; set; }

    public virtual DbSet<PacTipoViviendum> PacTipoVivienda { get; set; }

    public virtual DbSet<PacTipoconstruccion> PacTipoconstruccions { get; set; }

    public virtual DbSet<PacZona> PacZonas { get; set; }

    public virtual DbSet<PeriodoCircuito> PeriodoCircuitos { get; set; }

    public virtual DbSet<StatusCircuito> StatusCircuitos { get; set; }

    public virtual DbSet<SubTb> SubTbs { get; set; }

    public virtual DbSet<TsBasalRegistro> TsBasalRegistros { get; set; }

    public virtual DbSet<Tslog> Tslogs { get; set; }

    public virtual DbSet<Uactividad> Uactividads { get; set; }

    public virtual DbSet<CitaEvento> CitaEventos { get; set; }

    public virtual DbSet<CoberturasEncamamiento> CoberturasEncamamientos { get; set; }

    public virtual DbSet<CohortePaciente> CohortePacientes { get; set; }

    public virtual DbSet<LogCargaMedica> LogCargaMedicas { get; set; }

    public virtual DbSet<Medico> Medicos { get; set; }

    public virtual DbSet<ReasignacionesTemporale> ReasignacionesTemporales { get; set; }

    public DbSet<MedicoAusencia> MedicoAusencias { get; set; }

    public DbSet<ParametrosConfiguracion> ParametrosConfiguracion { get; set; }

    public DbSet<MedicoDescanso> MedicoDescansos { get; set; }

    public DbSet<Especialidad> Especialidades { get; set; }

    public DbSet<MedicoEspecialidad> MedicosEspecialidades { get; set; }

    public DbSet<CitaGeneral> PAC_CitasGeneral { get; set; }

    public DbSet<BloqueoSubBloqueGlobal> BloqueosSubBloqueGlobal { get; set; }

    public DbSet<HorarioMedicoDia> HorariosPorMedicoDia { get; set; }

    public DbSet<MenuItem> MenuItems { get; set; }

    public DbSet<MenuPerfil> MenuPerfiles { get; set; }

    public DbSet<MenuUbicacion> MenuUbicaciones { get; set; }

    public DbSet<CitaFuturaDto> CitasFuturas { get; set; }

    public DbSet<PacientesTSDto> PacientesTS => Set<PacientesTSDto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CitaFuturaDto>().HasNoKey(); // resultado de SP
        modelBuilder.Entity<PacientesTSDto>().HasNoKey();        

        modelBuilder.Entity<Medico>().ToTable("Profesionales");

        modelBuilder.Entity<MenuItem>(e =>
        {
            e.ToTable("MenuItems");
            e.HasKey(x => x.Id);
            e.Property(x => x.Titulo).HasMaxLength(100).IsRequired();
            e.Property(x => x.Controller).HasMaxLength(100);
            e.Property(x => x.Action).HasMaxLength(100);
            e.Property(x => x.Area).HasMaxLength(100);
            e.Property(x => x.Url).HasMaxLength(300);
            e.Property(x => x.IconCss).HasMaxLength(100);

            e.HasMany(x => x.Children)
             .WithOne()                               // no tienes navegación "Parent", así que sin inversa
             .HasForeignKey(x => x.ParentId)         // <- ¡clave!
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MenuPerfil>(e =>
        {
            e.ToTable("MenuPerfiles");
            e.HasKey(x => new { x.MenuId, x.IdPerfil });

            e.HasOne(x => x.Menu)
             .WithMany(m => m.Perfiles)
             .HasForeignKey(x => x.MenuId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MenuUbicacion>(e =>
        {
            e.ToTable("MenuUbicaciones");
            e.HasKey(x => new { x.MenuId, x.IdDBAcceso });

            e.HasOne(x => x.Menu)
             .WithMany(m => m.Ubicaciones)
             .HasForeignKey(x => x.MenuId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BloqueoSubBloqueGlobal>(entity =>
        {
            entity.HasKey(e => e.IdBloqueo); // Clave primaria

            entity.Property(e => e.Motivo)
                .HasMaxLength(250);

            entity.Property(e => e.UsuarioCrea)
                .HasMaxLength(50);

           

        });

        modelBuilder.Entity<MedicoEspecialidad>()
                .Property(e => e.FechaAsignacion)
                .HasDefaultValueSql("GETDATE()");

        modelBuilder.Entity<Especialidad>()
                .Property(e => e.FechaCrea)
                .HasDefaultValueSql("GETDATE()");

        modelBuilder.Entity<MedicoDescanso>(entity =>
        {
            entity.HasKey(e => new { e.IdMedico, e.IdBloqueH });

            entity.ToTable("MedicoDescansos"); // o el nombre real de tu tabla

            entity.Property(e => e.IdBloqueH).HasColumnName("Id_Bloque_H");

            entity.HasOne(e => e.Medico)
                .WithMany()
                .HasForeignKey(e => e.IdMedico)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(e => e.Horario)
                .WithMany()
                .HasForeignKey(e => e.IdBloqueH)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        // Configurar la relación entre MedicoAusencia y Medico
        modelBuilder.Entity<MedicoAusencia>()
            .HasOne(ma => ma.Medico)  // MedicoAusencia tiene una relación con Medico
            .WithMany()  // Si un médico puede tener varias ausencias
            .HasForeignKey(ma => ma.IdMedico);  // La clave foránea en MedicoAusencia

        modelBuilder.Entity<CitasFechasNodisponible>(entity =>
        {
            entity.HasKey(e => e.IdCitaNoDisponible).HasName("PK__CITAS_FE__2A1042452E0A5707");

            entity.ToTable("CITAS_FECHAS_NODISPONIBLES");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaCrea)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FEchaCrea");
            entity.Property(e => e.FechaNoDisponible).HasColumnType("datetime");
        });

        modelBuilder.Entity<CitasFeriado>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CITAS_FERIADOS");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IdFeriados).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<GrupoCircuito>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("GRUPO_CIRCUITO");

            entity.Property(e => e.IdGrupo).ValueGeneratedOnAdd();
            entity.Property(e => e.NomGrupo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nom_Grupo");
        });

        modelBuilder.Entity<HorarioCitasLaboratorio>(entity =>
        {
            entity.HasKey(e => e.IdHorarioLab).HasName("PK__Horario___B0DEA10844C367AF");

            entity.ToTable("Horario_Citas_Laboratorio");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.EstatusHorario)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.FechaCrea)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModifica).HasColumnType("datetime");
            entity.Property(e => e.HoraFinal)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.HoraInicial)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UsuarioCrea)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UsuarioModifica)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HorariosJornadaCita>(entity =>
        {
            entity
                .HasKey(e => e.IdBloqueH)
                .HasName("PK_HORARIOS_JORNADA_CITAS"); // opcional
            entity
                .ToTable("HORARIOS_JORNADA_CITAS");

            entity.Property(e => e.AgrupadorHorario)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.DescHorario)
                .HasMaxLength(50)
                .HasColumnName("Desc_Horario");
            entity.Property(e => e.EstatusHorario)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("Estatus_Horario");
            entity.Property(e => e.FechaCrea).HasColumnType("datetime");
            entity.Property(e => e.FechaModifica).HasColumnType("datetime");
            entity.Property(e => e.HoraFinal)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.HoraInicial)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.HorarioEspecial)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("Horario_Especial");
            entity.Property(e => e.IdBloqueH)
                .ValueGeneratedOnAdd()
                .HasColumnName("Id_Bloque_H");
            entity.Property(e => e.HoraIni).HasColumnType("time");
            entity.Property(e => e.HoraFn).HasColumnType("time");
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

        modelBuilder.Entity<LogSy>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Campo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Tabla)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Usuario)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ValorAnterior)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ValorNuevo)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacBasalesPersonasdx>(entity =>
        {
            entity.HasKey(e => e.IdBasalesPersonasDx).HasName("PK_PAC_QUIENCONOCEDX_1");

            entity.ToTable("PAC_BASALES_PERSONASDX");

            entity.Property(e => e.IdBasalesPersonasDx).HasColumnName("IdBasales_PersonasDx");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdBasalesTs).HasColumnName("IdBasalesTS");
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacBasalesProbidentificado>(entity =>
        {
            entity.HasKey(e => e.IdBasalesProbIdentificados);

            entity.ToTable("PAC_BASALES_PROBIDENTIFICADOS");

            entity.Property(e => e.IdBasalesProbIdentificados).HasColumnName("IdBasales_ProbIdentificados");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdBasalesTs).HasColumnName("IdBasalesTS");
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacBasalesT>(entity =>
        {
            entity.HasKey(e => e.IdBasalesTs);

            entity.ToTable("PAC_BASALES_TS");

            entity.Property(e => e.IdBasalesTs).HasColumnName("IdBasalesTS");
            entity.Property(e => e.FechaEstudioSe)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_estudioSE");
            entity.Property(e => e.FechaModificacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
            entity.Property(e => e.Observaciones).HasMaxLength(150);
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacCircuitoAdherencium>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_CIRCUITO_ADHERENCIA");

            entity.Property(e => e.FechaIngreso)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Ingreso");
            entity.Property(e => e.FechaMod)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Mod");
            entity.Property(e => e.IdCircuito).ValueGeneratedOnAdd();
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacCita>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_CITAS");

            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaProximaVisita).HasColumnType("datetime");
            entity.Property(e => e.HorarioEspecial)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.IdCitas).ValueGeneratedOnAdd();
            entity.Property(e => e.MedicoAsignado)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NuevosHorarios)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.OrigneCia)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.TipoCita)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Usuario).HasMaxLength(50);
            entity.Property(e => e.UsuarioModifica)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacCitasBk>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_CITAS_BK");

            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaProximaVisita).HasColumnType("datetime");
            entity.Property(e => e.HorarioEspecial)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.IdCitas).ValueGeneratedOnAdd();
            entity.Property(e => e.MedicoAsignado)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NuevosHorarios)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.OrigneCia)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.TipoCita)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Usuario).HasMaxLength(50);
            entity.Property(e => e.UsuarioModifica)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacCitasPediatrium>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_CITAS_PEDIATRIA");

            entity.Property(e => e.FechaProximaVisita)
                .HasMaxLength(20)
                .HasColumnName("Fecha_Proxima_Visita");
            entity.Property(e => e.FechaVisita)
                .HasMaxLength(20)
                .HasColumnName("Fecha_Visita");
            entity.Property(e => e.IdCita)
                .ValueGeneratedOnAdd()
                .HasColumnName("Id_Cita");
            entity.Property(e => e.IdHorario).HasColumnName("Id_Horario");
            entity.Property(e => e.IdPac).HasColumnName("Id_Pac");
            entity.Property(e => e.Nhc)
                .HasMaxLength(10)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<PacCitaslaboratorio>(entity =>
        {
            entity.HasKey(e => e.IdCitaLaboratorio).HasName("PK__PAC_CITA__841281CA0D423E1D");

            entity.ToTable("PAC_CITASLABORATORIO");

            entity.Property(e => e.AsistioPaciente)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.FechaAsistencia).HasColumnType("datetime");
            entity.Property(e => e.FechaCita).HasColumnType("datetime");
            entity.Property(e => e.FechaCrea)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModifica).HasColumnType("datetime");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NHC");
            entity.Property(e => e.OrigneCia)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.TipoCita)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.UsuarioCrea)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UsuarioMarcaAsistencia)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UsuarioModifica)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacClinica>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_CLINICA");

            entity.Property(e => e.Clinica)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IdClinica).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<PacCondicionesServicio>(entity =>
        {
            entity.HasKey(e => e.IdCondicionesServicios);

            entity.ToTable("PAC_CONDICIONES_SERVICIOS");

            entity.Property(e => e.IdCondicionesServicios).HasColumnName("IdCondiciones_Servicios");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdBasalesTs).HasColumnName("IdBasalesTS");
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacCondicionesTipoconstruccion>(entity =>
        {
            entity.HasKey(e => e.IdCondicionesTipoConstruccion);

            entity.ToTable("PAC_CONDICIONES_TIPOCONSTRUCCION");

            entity.Property(e => e.IdCondicionesTipoConstruccion).HasColumnName("IdCondiciones_TipoConstruccion");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdBasalesTs).HasColumnName("IdBasalesTS");
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacCondicionesTipoviviendum>(entity =>
        {
            entity.HasKey(e => e.IdCondicionesTipoVivienda);

            entity.ToTable("PAC_CONDICIONES_TIPOVIVIENDA");

            entity.Property(e => e.IdCondicionesTipoVivienda).HasColumnName("IdCondiciones_TipoVivienda");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdBasalesTs).HasColumnName("IdBasalesTS");
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacCondicionesviviendum>(entity =>
        {
            entity.HasKey(e => e.IdCondicionesVivienda).HasName("PK_PAC_CONDICIONES_VIVIENDA");

            entity.ToTable("PAC_CONDICIONESVIVIENDA");

            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdBasalesTs).HasColumnName("IdBasalesTS");
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacConocedx>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_CONOCEDX");

            entity.Property(e => e.IdConoceDx).ValueGeneratedOnAdd();
            entity.Property(e => e.NomConoceDx)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacCoordinacione>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_COORDINACIONES");

            entity.Property(e => e.DescripcionCoordinacion)
                .HasMaxLength(100)
                .HasColumnName("Descripcion_Coordinacion");
            entity.Property(e => e.IdCoordinacion).ValueGeneratedOnAdd();
            entity.Property(e => e.NomCoordinacion)
                .HasMaxLength(50)
                .HasColumnName("Nom_Coordinacion");
            entity.Property(e => e.TipoCoordinacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Tipo_Coordinacion");
        });

        modelBuilder.Entity<PacDepartamento>(entity =>
        {
            entity.HasKey(e => e.IdDepartamento).HasName("PK__PAC_Depa__787A433D806407C5");

            entity.ToTable("PAC_Departamentos");

            entity.Property(e => e.DepartamentoDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdPaisNavigation).WithMany(p => p.PacDepartamentos)
                .HasForeignKey(d => d.IdPais)
                .HasConstraintName("FK__PAC_Depar__IdPai__3EFC4F81");
        });

        modelBuilder.Entity<PacGrupofamiliar>(entity =>
        {
            entity.HasKey(e => e.IdGrupoFamiliar).HasName("PK_GRUPO_FAMILIAR");

            entity.ToTable("PAC_GRUPOFAMILIAR");

            entity.Property(e => e.ConoceDx)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Estatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.IdBasalesTs).HasColumnName("IdBasalesTS");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacGrupofamiliarTemp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_GRUPOFAMILIAR_temp");

            entity.Property(e => e.ConoceDx)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Estatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.IdGrupoFamiliar).ValueGeneratedOnAdd();
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacHistoricoDireccion>(entity =>
        {
            entity.HasKey(e => e.IdHistoritoDireccion).HasName("PK__PAC_Hist__D1372A6E0583E251");

            entity.ToTable("PAC_HistoricoDireccion");

            entity.Property(e => e.Direccion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<PacHistoricoTelefono>(entity =>
        {
            entity.HasKey(e => e.IdHistoricoTelefono).HasName("PK__PAC_Hist__55B5A610CE7464CA");

            entity.ToTable("PAC_HistoricoTelefono");

            entity.Property(e => e.ConTx1)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ConTX1");
            entity.Property(e => e.ConTx2)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ConTX2");
            entity.Property(e => e.ConTx3)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ConTX3");
            entity.Property(e => e.ConTx4)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ConTX4");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NHC");
            entity.Property(e => e.PerTel1)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.PerTel2)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.PerTel3)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.PerTel4)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Telefono1)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Telefono2)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Telefono3)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Telefono4)
                .HasMaxLength(25)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacIngreso>(entity =>
        {
            entity.HasKey(e => e.IdIngresos);

            entity.ToTable("PAC_INGRESOS");

            entity.Property(e => e.DeficitSuperavit).HasColumnType("smallmoney");
            entity.Property(e => e.EgresoAgua).HasColumnType("smallmoney");
            entity.Property(e => e.EgresoAlimentacion).HasColumnType("smallmoney");
            entity.Property(e => e.EgresoBasura).HasColumnType("smallmoney");
            entity.Property(e => e.EgresoCable).HasColumnType("smallmoney");
            entity.Property(e => e.EgresoEducacion).HasColumnType("smallmoney");
            entity.Property(e => e.EgresoEe)
                .HasColumnType("smallmoney")
                .HasColumnName("EgresoEE");
            entity.Property(e => e.EgresoOtros).HasColumnType("smallmoney");
            entity.Property(e => e.EgresoTelefono).HasColumnType("smallmoney");
            entity.Property(e => e.EgresoTransporte).HasColumnType("smallmoney");
            entity.Property(e => e.EgresoVivienda).HasColumnType("smallmoney");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdBasalesTs).HasColumnName("IdBasalesTS");
            entity.Property(e => e.Ingresos).HasColumnType("smallmoney");
            entity.Property(e => e.IngresosHogar).HasColumnType("smallmoney");
            entity.Property(e => e.TotalEgresos).HasColumnType("smallmoney");
            entity.Property(e => e.TotalIngresos).HasColumnType("smallmoney");
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<PacJornadum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_JORNADA");

            entity.Property(e => e.IdJornada).ValueGeneratedOnAdd();
            entity.Property(e => e.Jornada)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacMunicipio>(entity =>
        {
            entity.HasKey(e => e.IdMunicipio).HasName("PK__PAC_Muni__610059783B3A7EB8");

            entity.ToTable("PAC_Municipios");

            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MunicipioDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdDepartamentoNavigation).WithMany(p => p.PacMunicipios)
                .HasForeignKey(d => d.IdDepartamento)
                .HasConstraintName("FK__PAC_Munic__IdDep__42CCE065");

            entity.HasOne(d => d.IdPaisNavigation).WithMany(p => p.PacMunicipios)
                .HasForeignKey(d => d.IdPais)
                .HasConstraintName("FK__PAC_Munic__IdPai__43C1049E");
        });

        modelBuilder.Entity<PacNiveleducativo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_NIVELEDUCATIVO");

            entity.Property(e => e.IdNivelEducativo).ValueGeneratedOnAdd();
            entity.Property(e => e.NomNivelEducativo).HasMaxLength(50);
        });

        modelBuilder.Entity<PacPacienteMedico>(entity =>
        {
            entity.HasKey(e => e.IdPacMed).HasName("PK__PAC_Paci__4C92FB5982DC264B");

            entity.ToTable("PAC_PacienteMedico");

            entity.Property(e => e.FechaCrea)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModifica).HasColumnType("datetime");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NHC");
            entity.Property(e => e.UsuarioMedico)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacPacientesT>(entity =>
        {
            entity.HasKey(e => e.IdPacienteTs).HasName("PK__PAC_Paci__3F24397AE822355D");

            entity.ToTable("PAC_PacientesTS");

            entity.Property(e => e.IdPacienteTs).HasColumnName("IdPacienteTS");
            entity.Property(e => e.ConoceTxtelefono1)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ConoceTXTelefono1");
            entity.Property(e => e.ConoceTxtelefono2)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ConoceTXTelefono2");
            entity.Property(e => e.ConoceTxtelefono3)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ConoceTXTelefono3");
            entity.Property(e => e.ConoceTxtelefono4)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ConoceTXTelefono4");
            entity.Property(e => e.Direccion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.EntregoDpi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("EntregoDPI");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NHC");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("observaciones");
            entity.Property(e => e.PerteneceTelefono1)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.PerteneceTelefono2)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.PerteneceTelefono3)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.PerteneceTelefono4)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Telefono1)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Telefono2)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Telefono3)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Telefono4)
                .HasMaxLength(25)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacPai>(entity =>
        {
            entity.HasKey(e => e.IdPais).HasName("PK__PAC_Pais__FC850A7B711155E4");

            entity.ToTable("PAC_Pais");

            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaisDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacPersonasdx>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_PERSONASDX");

            entity.Property(e => e.IdPersonasDx).ValueGeneratedOnAdd();
            entity.Property(e => e.NomPersonaDx)
                .HasMaxLength(50)
                .HasColumnName("NomPersonaDX");
        });

        modelBuilder.Entity<PacPerteneceTelefono>(entity =>
        {
            entity.HasKey(e => e.IdPeteneceTelefono).HasName("PK__PAC_Pert__5240A217778ED6A5");

            entity.ToTable("PAC_PerteneceTelefono");

            entity.Property(e => e.IdPeteneceTelefono).HasColumnName("idPeteneceTelefono");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PerteneceTabrevia)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("PerteneceTAbrevia");
            entity.Property(e => e.PerteneceTdescripcion)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PacProbidentificado>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_PROBIDENTIFICADOS");

            entity.Property(e => e.IdProbIdentificados).ValueGeneratedOnAdd();
            entity.Property(e => e.NomProbIdentificados).HasMaxLength(50);
        });

        modelBuilder.Entity<PacRelIntrafamiliare>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_REL_INTRAFAMILIARES");

            entity.Property(e => e.IdRelIntraFamiliares).ValueGeneratedOnAdd();
            entity.Property(e => e.NomRelIntraFamiliares).HasMaxLength(50);
        });

        modelBuilder.Entity<PacServicio>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_SERVICIOS");

            entity.Property(e => e.IdServicios).ValueGeneratedOnAdd();
            entity.Property(e => e.NomServicios).HasMaxLength(50);
        });

        modelBuilder.Entity<PacSituacionlaboral>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_SITUACIONLABORAL");

            entity.Property(e => e.IdSituacionLaboral).ValueGeneratedOnAdd();
            entity.Property(e => e.NomSituacionLaboral).HasMaxLength(50);
        });

        modelBuilder.Entity<PacTipoRelacion>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_TIPO_RELACION");

            entity.Property(e => e.IdTipoRelacion).ValueGeneratedOnAdd();
            entity.Property(e => e.NomTipoRelacion).HasMaxLength(50);
        });

        modelBuilder.Entity<PacTipoViviendum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_TIPO_VIVIENDA");

            entity.Property(e => e.IdTipoVivienda).ValueGeneratedOnAdd();
            entity.Property(e => e.NomTipoVivienda).HasMaxLength(50);
        });

        modelBuilder.Entity<PacTipoconstruccion>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_TIPOCONSTRUCCION");

            entity.Property(e => e.IdTipoConstruccion).ValueGeneratedOnAdd();
            entity.Property(e => e.NomTipoConstruccion).HasMaxLength(50);
        });

        modelBuilder.Entity<PacZona>(entity =>
        {
            entity.HasKey(e => e.IdZona).HasName("PK__PAC_Zona__F631C12D16C2D011");

            entity.ToTable("PAC_Zonas");

            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ZonaDescripcion)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.HasOne(d => d.IdDepartamentoNavigation).WithMany(p => p.PacZonas)
                .HasForeignKey(d => d.IdDepartamento)
                .HasConstraintName("FK__PAC_Zonas__IdDep__4885B9BB");

            entity.HasOne(d => d.IdMunicipioNavigation).WithMany(p => p.PacZonas)
                .HasForeignKey(d => d.IdMunicipio)
                .HasConstraintName("FK__PAC_Zonas__IdMun__47919582");

            entity.HasOne(d => d.IdPaisNavigation).WithMany(p => p.PacZonas)
                .HasForeignKey(d => d.IdPais)
                .HasConstraintName("FK__PAC_Zonas__IdPai__4979DDF4");
        });

        modelBuilder.Entity<PeriodoCircuito>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PERIODO_CIRCUITO");

            entity.Property(e => e.DescripcionPeriodo)
                .HasMaxLength(50)
                .HasColumnName("Descripcion_Periodo");
            entity.Property(e => e.IdPeriodo).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<StatusCircuito>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("STATUS_CIRCUITO");

            entity.Property(e => e.IdStatus).ValueGeneratedOnAdd();
            entity.Property(e => e.NomStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nom_Status");
        });

        modelBuilder.Entity<SubTb>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sub_TB");

            entity.Property(e => e.IdSTb).HasColumnName("IdS_TB");
            entity.Property(e => e.NombreSTb)
                .HasMaxLength(100)
                .HasColumnName("Nombre_S_TB");
        });

        modelBuilder.Entity<TsBasalRegistro>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TS_Basal_Registros");

            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.Descripcion2).HasMaxLength(200);
            entity.Property(e => e.IdBasalesTs).HasColumnName("IdBasalesTS");
            entity.Property(e => e.IdSTb).HasColumnName("IdS_TB");
            entity.Property(e => e.IdTsregistros).HasColumnName("IdTSRegistros");
            entity.Property(e => e.TipoCampo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tipo_campo");
        });

        modelBuilder.Entity<Tslog>(entity =>
        {
            entity.ToTable("TSLogs");

            entity.Property(e => e.TimeStamp).HasColumnType("datetime");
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

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

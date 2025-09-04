using System;
using System.Collections.Generic;
using ManguaCitas.Models.ManguaSQL;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Data.ManguaSQL;

public partial class ManguaSQLContext : DbContext
{
    public ManguaSQLContext()
    {
    }

    public ManguaSQLContext(DbContextOptions<ManguaSQLContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AnaBioquimica> AnaBioquimicas { get; set; }

    public virtual DbSet<AnaCitologium> AnaCitologia { get; set; }

    public virtual DbSet<AnaEspecial> AnaEspecials { get; set; }

    public virtual DbSet<AnaHematologium> AnaHematologia { get; set; }

    public virtual DbSet<AnaMicroMMicroorganismo> AnaMicroMMicroorganismos { get; set; }

    public virtual DbSet<AnaMicroMProcedimiento> AnaMicroMProcedimientos { get; set; }

    public virtual DbSet<AnaMicroMTipomicro> AnaMicroMTipomicros { get; set; }

    public virtual DbSet<AnaMicrobiologium> AnaMicrobiologia { get; set; }

    public virtual DbSet<AnaSerologium> AnaSerologia { get; set; }

    public virtual DbSet<AnalisisRebotesLinealPaciente> AnalisisRebotesLinealPacientes { get; set; }

    public virtual DbSet<AnalisisRebotesPaciente> AnalisisRebotesPacientes { get; set; }

    public virtual DbSet<AnalisisRebotesParesPaciente> AnalisisRebotesParesPacientes { get; set; }

    public virtual DbSet<AnaseroMIdentidad> AnaseroMIdentidads { get; set; }

    public virtual DbSet<BkCoorte> BkCoortes { get; set; }

    public virtual DbSet<CambiosEsquema> CambiosEsquemas { get; set; }

    public virtual DbSet<CargasVirale> CargasVirales { get; set; }

    public virtual DbSet<CcMErrCausa> CcMErrCausas { get; set; }

    public virtual DbSet<CcMErrListum> CcMErrLista { get; set; }

    public virtual DbSet<CcMErrStatus> CcMErrStatuses { get; set; }

    public virtual DbSet<CcPacErr> CcPacErrs { get; set; }

    public virtual DbSet<CriteriosDefinicionGv> CriteriosDefinicionGvs { get; set; }

    public virtual DbSet<Date> Dates { get; set; }

    public virtual DbSet<Dato> Datos { get; set; }

    public virtual DbSet<Dato1> Datos1 { get; set; }

    public virtual DbSet<DatosPrueba> DatosPruebas { get; set; }

    public virtual DbSet<DetalleRebotesVirale> DetalleRebotesVirales { get; set; }

    public virtual DbSet<DimFecha> DimFechas { get; set; }

    public virtual DbSet<Duplicado> Duplicados { get; set; }

    public virtual DbSet<EnfermedadPac> EnfermedadPacs { get; set; }

    public virtual DbSet<EsquemaCorrecto> EsquemaCorrectos { get; set; }

    public virtual DbSet<EsquemaCorrecto1> EsquemaCorrecto1s { get; set; }

    public virtual DbSet<EstudioCambiosEsquema> EstudioCambiosEsquemas { get; set; }

    public virtual DbSet<ExpAlteracion> ExpAlteracions { get; set; }

    public virtual DbSet<ExpMAlteracione> ExpMAlteraciones { get; set; }

    public virtual DbSet<ExpMTipoexploracion> ExpMTipoexploracions { get; set; }

    public virtual DbSet<ExpOtraAlteracion> ExpOtraAlteracions { get; set; }

    public virtual DbSet<Exploracion> Exploracions { get; set; }

    public virtual DbSet<FechaPrimeraMuestraMangua> FechaPrimeraMuestraManguas { get; set; }

    public virtual DbSet<Gestacion> Gestacions { get; set; }

    public virtual DbSet<GestacionAlcDroga> GestacionAlcDrogas { get; set; }

    public virtual DbSet<GestacionHistorium> GestacionHistoria { get; set; }

    public virtual DbSet<GestacionMLugarFin> GestacionMLugarFins { get; set; }

    public virtual DbSet<GestacionMMotivoInterrupcion> GestacionMMotivoInterrupcions { get; set; }

    public virtual DbSet<GestacionMResultadoEmbarazo> GestacionMResultadoEmbarazos { get; set; }

    public virtual DbSet<HistoriaCambio> HistoriaCambios { get; set; }

    public virtual DbSet<Imagen> Imagens { get; set; }

    public virtual DbSet<ImgMImagen> ImgMImagens { get; set; }

    public virtual DbSet<Ingreso> Ingresos { get; set; }

    public virtual DbSet<IngresoMMotivoaltum> IngresoMMotivoalta { get; set; }

    public virtual DbSet<It> Its { get; set; }

    public virtual DbSet<ItsMAgente> ItsMAgentes { get; set; }

    public virtual DbSet<ItsMSindrome> ItsMSindromes { get; set; }

    public virtual DbSet<ListaAdherencia> ListaAdherencias { get; set; }

    public virtual DbSet<ListaAnaBioquimicaMangua> ListaAnaBioquimicaManguas { get; set; }

    public virtual DbSet<ListaAnaHematologiaMangua> ListaAnaHematologiaManguas { get; set; }

    public virtual DbSet<ListaCambiosEsquema> ListaCambiosEsquemas { get; set; }

    public virtual DbSet<ListaCargaViralMangua> ListaCargaViralManguas { get; set; }

    public virtual DbSet<ListaCd4Mangua> ListaCd4Manguas { get; set; }

    public virtual DbSet<ListaRebotesVirale> ListaRebotesVirales { get; set; }

    public virtual DbSet<MComunidadLinguistica> MComunidadLinguisticas { get; set; }

    public virtual DbSet<MDepartamento> MDepartamentos { get; set; }

    public virtual DbSet<MDiscapacidad> MDiscapacidads { get; set; }

    public virtual DbSet<MEnfermedadCim10> MEnfermedadCim10s { get; set; }

    public virtual DbSet<MEnfermedadDefinitorium> MEnfermedadDefinitoria { get; set; }

    public virtual DbSet<MEnfermedadRelacionadum> MEnfermedadRelacionada { get; set; }

    public virtual DbSet<MHospital> MHospitals { get; set; }

    public virtual DbSet<MMetodoPlanificacion> MMetodoPlanificacions { get; set; }

    public virtual DbSet<MMotivosIngreso> MMotivosIngresos { get; set; }

    public virtual DbSet<MMunicipio> MMunicipios { get; set; }

    public virtual DbSet<MNanr> MNanrs { get; set; }

    public virtual DbSet<MPositivoNegativo> MPositivoNegativos { get; set; }

    public virtual DbSet<MPositivoNegativoDesc> MPositivoNegativoDescs { get; set; }

    public virtual DbSet<MPositivoNegativoGri> MPositivoNegativoGris { get; set; }

    public virtual DbSet<MPositivoNegativoMissing> MPositivoNegativoMissings { get; set; }

    public virtual DbSet<MPositivoNegativoNoespecifico> MPositivoNegativoNoespecificos { get; set; }

    public virtual DbSet<MPpd> MPpds { get; set; }

    public virtual DbSet<MSiempreNunca> MSiempreNuncas { get; set; }

    public virtual DbSet<MSino> MSinos { get; set; }

    public virtual DbSet<MSinonc> MSinoncs { get; set; }

    public virtual DbSet<Observacione> Observaciones { get; set; }

    public virtual DbSet<PacBaja> PacBajas { get; set; }

    public virtual DbSet<PacBajaEnfContribuyente> PacBajaEnfContribuyentes { get; set; }

    public virtual DbSet<PacBasale> PacBasales { get; set; }

    public virtual DbSet<PacBasalesTmp> PacBasalesTmps { get; set; }

    public virtual DbSet<PacConductariesgo> PacConductariesgos { get; set; }

    public virtual DbSet<PacDroga> PacDrogas { get; set; }

    public virtual DbSet<PacId> PacIds { get; set; }

    public virtual DbSet<PacIdT> PacIdTs { get; set; }

    public virtual DbSet<PacInterconsultaMTipo> PacInterconsultaMTipos { get; set; }

    public virtual DbSet<PacInterconsultum> PacInterconsulta { get; set; }

    public virtual DbSet<PacMDroga> PacMDrogas { get; set; }

    public virtual DbSet<PacMEstadoSerologico> PacMEstadoSerologicos { get; set; }

    public virtual DbSet<PacMEstadocivil> PacMEstadocivils { get; set; }

    public virtual DbSet<PacMEtnium> PacMEtnia { get; set; }

    public virtual DbSet<PacMGenero> PacMGeneros { get; set; }

    public virtual DbSet<PacMGruposanguineo> PacMGruposanguineos { get; set; }

    public virtual DbSet<PacMGrupotransmision> PacMGrupotransmisions { get; set; }

    public virtual DbSet<PacMGrupovulnerabilidad> PacMGrupovulnerabilidads { get; set; }

    public virtual DbSet<PacMKarnofsky> PacMKarnofskies { get; set; }

    public virtual DbSet<PacMMotivobaja> PacMMotivobajas { get; set; }

    public virtual DbSet<PacMNiveleducativo> PacMNiveleducativos { get; set; }

    public virtual DbSet<PacMOrientacionsexual> PacMOrientacionsexuals { get; set; }

    public virtual DbSet<PacMPai> PacMPais { get; set; }

    public virtual DbSet<PacMProcedencium> PacMProcedencia { get; set; }

    public virtual DbSet<PacMReligion> PacMReligions { get; set; }

    public virtual DbSet<PacMSituacionlaboral> PacMSituacionlaborals { get; set; }

    public virtual DbSet<PacMSituacionvihRazon> PacMSituacionvihRazons { get; set; }

    public virtual DbSet<PacMSituacionvihTipocentro> PacMSituacionvihTipocentros { get; set; }

    public virtual DbSet<PacMTipoparejasexual> PacMTipoparejasexuals { get; set; }

    public virtual DbSet<PacPersonacontacto> PacPersonacontactos { get; set; }

    public virtual DbSet<PacRelacion> PacRelacions { get; set; }

    public virtual DbSet<PacRelacionMTipo> PacRelacionMTipos { get; set; }

    public virtual DbSet<PacSituacionvih> PacSituacionvihs { get; set; }

    public virtual DbSet<PacSociodemog> PacSociodemogs { get; set; }

    public virtual DbSet<PacVidasexual> PacVidasexuals { get; set; }

    public virtual DbSet<PacsEstudioCambiosEsquema> PacsEstudioCambiosEsquemas { get; set; }

    public virtual DbSet<ParesRebotesVirale> ParesRebotesVirales { get; set; }

    public virtual DbSet<PediatricoBasale> PediatricoBasales { get; set; }

    public virtual DbSet<PediatricoMAmniorrexi> PediatricoMAmniorrexis { get; set; }

    public virtual DbSet<PediatricoMAspectoLiquido> PediatricoMAspectoLiquidos { get; set; }

    public virtual DbSet<PediatricoMGenero> PediatricoMGeneros { get; set; }

    public virtual DbSet<PediatricoMLactancium> PediatricoMLactancia { get; set; }

    public virtual DbSet<PediatricoMProcInvasivo> PediatricoMProcInvasivos { get; set; }

    public virtual DbSet<PediatricoMProfArv> PediatricoMProfArvs { get; set; }

    public virtual DbSet<PediatricoMTamanoCrecimiento> PediatricoMTamanoCrecimientos { get; set; }

    public virtual DbSet<PediatricoMTipoPresentacion> PediatricoMTipoPresentacions { get; set; }

    public virtual DbSet<PediatricoMViaParto> PediatricoMViaPartos { get; set; }

    public virtual DbSet<PersonaExt> PersonaExts { get; set; }

    public virtual DbSet<SegmentacionEdad> SegmentacionEdads { get; set; }

    public virtual DbSet<SignosvitMEstadio> SignosvitMEstadios { get; set; }

    public virtual DbSet<SignosvitMPapanicolau> SignosvitMPapanicolaus { get; set; }

    public virtual DbSet<SignosvitMTipovisitum> SignosvitMTipovisita { get; set; }

    public virtual DbSet<Signosvitale> Signosvitales { get; set; }

    public virtual DbSet<SignosvitalesPlanificacion> SignosvitalesPlanificacions { get; set; }

    public virtual DbSet<SignosvitalesT> SignosvitalesTs { get; set; }

    public virtual DbSet<Sintoma> Sintomas { get; set; }

    public virtual DbSet<SintomasMSintoma> SintomasMSintomas { get; set; }

    public virtual DbSet<SintomasMTipoSintoma> SintomasMTipoSintomas { get; set; }

    public virtual DbSet<Sintomatologium> Sintomatologia { get; set; }

    public virtual DbSet<TRange> TRanges { get; set; }

    public virtual DbSet<TblPopulation> TblPopulations { get; set; }

    public virtual DbSet<TratamientoArv> TratamientoArvs { get; set; }

    public virtual DbSet<TratamientoArvCodigo> TratamientoArvCodigos { get; set; }

    public virtual DbSet<TratamientoOtro> TratamientoOtros { get; set; }

    public virtual DbSet<TratamientoProfilaxis> TratamientoProfilaxes { get; set; }

    public virtual DbSet<TratamientoVacuna> TratamientoVacunas { get; set; }

    public virtual DbSet<TtmEfectossecundario> TtmEfectossecundarios { get; set; }

    public virtual DbSet<TtmMAdherencium> TtmMAdherencia { get; set; }

    public virtual DbSet<TtmMArv> TtmMArvs { get; set; }

    public virtual DbSet<TtmMArvDetalisado> TtmMArvDetalisados { get; set; }

    public virtual DbSet<TtmMArvEsquema> TtmMArvEsquemas { get; set; }

    public virtual DbSet<TtmMEfectosecundario> TtmMEfectosecundarios { get; set; }

    public virtual DbSet<TtmMFrecuencium> TtmMFrecuencia { get; set; }

    public virtual DbSet<TtmMMotivocambio> TtmMMotivocambios { get; set; }

    public virtual DbSet<TtmMNivelresistencium> TtmMNivelresistencia { get; set; }

    public virtual DbSet<TtmMOtro> TtmMOtros { get; set; }

    public virtual DbSet<TtmMPresentacion> TtmMPresentacions { get; set; }

    public virtual DbSet<TtmMPresentacionArv> TtmMPresentacionArvs { get; set; }

    public virtual DbSet<TtmMProfilaxis> TtmMProfilaxes { get; set; }

    public virtual DbSet<TtmMProveedor> TtmMProveedors { get; set; }

    public virtual DbSet<TtmMTipodosi> TtmMTipodoses { get; set; }

    public virtual DbSet<TtmMVacuna> TtmMVacunas { get; set; }

    public virtual DbSet<TtmMViaadministracion> TtmMViaadministracions { get; set; }

    public virtual DbSet<TtmResistencium> TtmResistencia { get; set; }

    public virtual DbSet<TtmVisitaFarmaciaMed> TtmVisitaFarmaciaMeds { get; set; }

    public virtual DbSet<TtmVisitaFarmaciaMedR> TtmVisitaFarmaciaMedRs { get; set; }

    public virtual DbSet<TtmVisitaFarmacium> TtmVisitaFarmacia { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<UsuarioPerfil> UsuarioPerfils { get; set; }

    public virtual DbSet<V1añoDiagnostico> V1añoDiagnosticos { get; set; }

    public virtual DbSet<VCd4MotivoBaja> VCd4MotivoBajas { get; set; }

    public virtual DbSet<VConsultaPaciente> VConsultaPacientes { get; set; }

    public virtual DbSet<VConsultaPacientesCv> VConsultaPacientesCvs { get; set; }

    public virtual DbSet<VCountPacId> VCountPacIds { get; set; }

    public virtual DbSet<VCvMotivoBaja> VCvMotivoBajas { get; set; }

    public virtual DbSet<VEsquemaActualFechaXpaciente> VEsquemaActualFechaXpacientes { get; set; }

    public virtual DbSet<VEsquemaActualIdxpaciente> VEsquemaActualIdxpacientes { get; set; }

    public virtual DbSet<VEsquemaActualXpaciente> VEsquemaActualXpacientes { get; set; }

    public virtual DbSet<VEsquemasArv> VEsquemasArvs { get; set; }

    public virtual DbSet<VEsquemasArvCodigo> VEsquemasArvCodigos { get; set; }

    public virtual DbSet<VEsquemasArvCodigoInfo> VEsquemasArvCodigoInfos { get; set; }

    public virtual DbSet<VListaPacientesEsquema> VListaPacientesEsquemas { get; set; }

    public virtual DbSet<VListaPacientesUltimoCd4> VListaPacientesUltimoCd4s { get; set; }

    public virtual DbSet<VMaxFechaAnaliticaCd4> VMaxFechaAnaliticaCd4s { get; set; }

    public virtual DbSet<VMaxFechaAnaliticaCv> VMaxFechaAnaliticaCvs { get; set; }

    public virtual DbSet<VMaxFechaAnaliticaPaciente> VMaxFechaAnaliticaPacientes { get; set; }

    public virtual DbSet<VMaxFechaAnaliticaPacienteCv> VMaxFechaAnaliticaPacienteCvs { get; set; }

    public virtual DbSet<VMaxFechaBajaMotivoBaja> VMaxFechaBajaMotivoBajas { get; set; }

    public virtual DbSet<VMaxFechaBajaPaciente> VMaxFechaBajaPacientes { get; set; }

    public virtual DbSet<VMaxFechaInicioArv> VMaxFechaInicioArvs { get; set; }

    public virtual DbSet<VMaxFechaVisitaPaciente> VMaxFechaVisitaPacientes { get; set; }

    public virtual DbSet<VProximaVisitum> VProximaVisita { get; set; }

    public virtual DbSet<VUltimaFechaVisitum> VUltimaFechaVisita { get; set; }

    public virtual DbSet<ValoresPorNhc> ValoresPorNhcs { get; set; }

    public virtual DbSet<XCamposOculto> XCamposOcultos { get; set; }

    public virtual DbSet<XDbParam> XDbParams { get; set; }

    public virtual DbSet<XGestacionConversion> XGestacionConversions { get; set; }

    public virtual DbSet<XLog> XLogs { get; set; }

    public virtual DbSet<XTable> XTables { get; set; }

    public virtual DbSet<XfForm> XfForms { get; set; }

    public virtual DbSet<XfFormItem> XfFormItems { get; set; }

    public virtual DbSet<XfPatientForm> XfPatientForms { get; set; }

    public virtual DbSet<XfPatientFormaDatum> XfPatientFormaData { get; set; }

    public virtual DbSet<XfTexto> XfTextos { get; set; }

    public virtual DbSet<XrIndicadore> XrIndicadores { get; set; }

    public virtual DbSet<XrProcedimiento> XrProcedimientos { get; set; }

    public virtual DbSet<XriEdadGr> XriEdadGrs { get; set; }

    public virtual DbSet<XriParametro> XriParametros { get; set; }

    public virtual DbSet<XriParametrosIndicador> XriParametrosIndicadors { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnaBioquimica>(entity =>
        {
            entity.HasKey(e => e.IdAnaliticaBioquimica)
                .HasName("aaaaaANA_BIOQUIMICA_PK")
                .IsClustered(false);

            entity.ToTable("ANA_BIOQUIMICA", tb => tb.HasComment("Datos analíticas tipo Bioquímica"));

            entity.HasIndex(e => new { e.IdPaciente, e.FechaAnalitica }, "IX_PacienteFecha").IsClustered();

            entity.HasIndex(e => e.IdPaciente, "IdPaciente");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDANA_BIOQUIMICA");

            entity.Property(e => e.IdAnaliticaBioquimica).ValueGeneratedNever();
            entity.Property(e => e.AcidoFolico).HasComment("Nous camps");
            entity.Property(e => e.Bbssdirecta).HasColumnName("BBSSDirecta");
            entity.Property(e => e.Bbssindirecta).HasColumnName("BBSSIndirecta");
            entity.Property(e => e.Bbsstotal).HasColumnName("BBSSTotal");
            entity.Property(e => e.Bun).HasColumnName("BUN");
            entity.Property(e => e.ColesterolHdl).HasColumnName("ColesterolHDL");
            entity.Property(e => e.ColesterolLdl).HasColumnName("ColesterolLDL");
            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.Ggt).HasColumnName("GGT");
            entity.Property(e => e.Ldh).HasColumnName("LDH");
            entity.Property(e => e.Tgo).HasColumnName("TGO");
            entity.Property(e => e.Tgp).HasColumnName("TGP");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.AnaBioquimicas)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ANA_BIOQUIMICA_FK00");
        });

        modelBuilder.Entity<AnaCitologium>(entity =>
        {
            entity.HasKey(e => e.IdAnalitica)
                .HasName("aaaaaANA_CITOLOGIA_PK")
                .IsClustered(false);

            entity.ToTable("ANA_CITOLOGIA", tb => tb.HasComment("Citología"));

            entity.Property(e => e.IdAnalitica)
                .ValueGeneratedNever()
                .HasComment("Identificador de tabla");
            entity.Property(e => e.FechaAnalitica)
                .HasComment("Fecha de la prueba")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion)
                .HasComment("Fecha y tiempo de modificación")
                .HasColumnType("datetime");
            entity.Property(e => e.IdPaciente).HasComment("Identificador del paciente");
            entity.Property(e => e.Ivaa)
                .HasComment("Prueba IVAA")
                .HasColumnName("IVAA");
            entity.Property(e => e.Papanicolau).HasComment("Papanicolau");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.AnaCitologia)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ANA_CITOLOGIA_FK00");

            entity.HasOne(d => d.IvaaNavigation).WithMany(p => p.AnaCitologia)
                .HasForeignKey(d => d.Ivaa)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ANA_CITOLOGIA_FK_IVAA");

            entity.HasOne(d => d.PapanicolauNavigation).WithMany(p => p.AnaCitologia)
                .HasForeignKey(d => d.Papanicolau)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ANA_CITOLOGIA_FK_Papanicolau");
        });

        modelBuilder.Entity<AnaEspecial>(entity =>
        {
            entity.HasKey(e => e.IdAnaliticaEspecial)
                .HasName("aaaaaANA_ESPECIAL_PK")
                .IsClustered(false);

            entity.ToTable("ANA_ESPECIAL", tb => tb.HasComment("Datos analíticas especiales"));

            entity.HasIndex(e => e.IdPaciente, "PAC_IDANA_ESPECIAL");

            entity.Property(e => e.IdAnaliticaEspecial).ValueGeneratedNever();
            entity.Property(e => e.Cd4).HasColumnName("CD4");
            entity.Property(e => e.Cd4Pc).HasColumnName("CD4_PC");
            entity.Property(e => e.Cd8).HasColumnName("CD8");
            entity.Property(e => e.Cd8Pc).HasColumnName("CD8_PC");
            entity.Property(e => e.CodigoSolicitudCd4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Codigo_Solicitud_CD4");
            entity.Property(e => e.CodigoSolicitudCv)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Codigo_Solicitud_CV");
            entity.Property(e => e.CvnoDetectable)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("CVNoDetectable");
            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.IdPruebaSolicitadaCd4).HasColumnName("id_prueba_solicitada_CD4");
            entity.Property(e => e.IdPruebaSolicitadaCv).HasColumnName("id_prueba_solicitada_CV");
            entity.Property(e => e.VihcvbDna).HasColumnName("VIHCVbDNA");
            entity.Property(e => e.Vihcvlog10).HasColumnName("VIHCVlog10");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.AnaEspecials)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ANA_ESPECIAL_FK00");
        });

        modelBuilder.Entity<AnaHematologium>(entity =>
        {
            entity.HasKey(e => e.IdAnaliticaHematologia)
                .HasName("aaaaaANA_HEMATOLOGIA_PK")
                .IsClustered(false);

            entity.ToTable("ANA_HEMATOLOGIA", tb => tb.HasComment("Datos analíticas tipo hematología"));

            entity.HasIndex(e => e.IdPaciente, "IdPaciente");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDANA_HEMATOLOGIA");

            entity.Property(e => e.IdAnaliticaHematologia).ValueGeneratedNever();
            entity.Property(e => e.Chcm).HasColumnName("CHCM");
            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.Mch)
                .HasComment("Camps nous (10)")
                .HasColumnName("MCH");
            entity.Property(e => e.Rdw).HasColumnName("RDW");
            entity.Property(e => e.Vcm).HasColumnName("VCM");
            entity.Property(e => e.Vse).HasColumnName("VSE");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.AnaHematologia)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ANA_HEMATOLOGIA_FK00");
        });

        modelBuilder.Entity<AnaMicroMMicroorganismo>(entity =>
        {
            entity.HasKey(e => e.IdMicroorganismo)
                .HasName("aaaaaANA_MICRO_M_MICROORGANISMO_PK")
                .IsClustered(false);

            entity.ToTable("ANA_MICRO_M_MICROORGANISMO", tb => tb.HasComment("Mantenimiento Microorganismos de las analíticas de Microbiología."));

            entity.HasIndex(e => e.TipoMicroorganismo, "{EB42F05F-02BE-4220-8A24-E62E6C2E1EDC}");

            entity.Property(e => e.IdMicroorganismo).ValueGeneratedNever();
            entity.Property(e => e.NomMicroorganismo).HasMaxLength(50);
            entity.Property(e => e.TipoMicroorganismo).HasDefaultValue(0);

            entity.HasOne(d => d.TipoMicroorganismoNavigation).WithMany(p => p.AnaMicroMMicroorganismos)
                .HasForeignKey(d => d.TipoMicroorganismo)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ANA_MICRO_M_MICROORGANISM_FK00");
        });

        modelBuilder.Entity<AnaMicroMProcedimiento>(entity =>
        {
            entity.HasKey(e => e.IdProcedimiento)
                .HasName("aaaaaANA_MICRO_M_PROCEDIMIENTO_PK")
                .IsClustered(false);

            entity.ToTable("ANA_MICRO_M_PROCEDIMIENTO", tb => tb.HasComment("Mantenimiento Microbiologia Procedimientos (tipo de muestra)"));

            entity.Property(e => e.IdProcedimiento).ValueGeneratedNever();
            entity.Property(e => e.NomProcedimiento).HasMaxLength(50);
        });

        modelBuilder.Entity<AnaMicroMTipomicro>(entity =>
        {
            entity.HasKey(e => e.IdTipoMicro)
                .HasName("aaaaaANA_MICRO_M_TIPOMICRO_PK")
                .IsClustered(false);

            entity.ToTable("ANA_MICRO_M_TIPOMICRO", tb => tb.HasComment("Mantenimiento tipos de microbios"));

            entity.Property(e => e.IdTipoMicro).ValueGeneratedNever();
            entity.Property(e => e.NomTipoMicro).HasMaxLength(50);
        });

        modelBuilder.Entity<AnaMicrobiologium>(entity =>
        {
            entity.HasKey(e => e.IdAnaliticaMicro)
                .HasName("aaaaaANA_MICROBIOLOGIA_PK")
                .IsClustered(false);

            entity.ToTable("ANA_MICROBIOLOGIA", tb => tb.HasComment("Datos analíticas de Microbiología"));

            entity.HasIndex(e => e.IdPaciente, "IdPaciente");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDANA_MICROBIOLOGIA");

            entity.HasIndex(e => e.Procedimiento, "{64F7CF96-AD23-4286-B428-44E4266D0E5D}");

            entity.HasIndex(e => e.Microorganismo, "{C9211EC4-92E5-4DCF-A2A4-CE0958E20DD2}");

            entity.HasIndex(e => e.TipoMicroorganismo, "{FE0060A4-29FD-46CD-A388-4E232C546D13}");

            entity.Property(e => e.IdAnaliticaMicro).ValueGeneratedNever();
            entity.Property(e => e.Colonias).HasComment("nou camp");
            entity.Property(e => e.FechaCultivo).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.OtroTipoMuestra)
                .HasMaxLength(100)
                .HasComment("nou camp");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.AnaMicrobiologia)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ANA_MICROBIOLOGIA_FK01");
        });

        modelBuilder.Entity<AnaSerologium>(entity =>
        {
            entity.HasKey(e => e.IdAnaliticaSerologia)
                .HasName("aaaaaANA_SEROLOGIA_PK")
                .IsClustered(false);

            entity.ToTable("ANA_SEROLOGIA", tb => tb.HasComment("Datos analíticas de serología"));

            entity.HasIndex(e => e.IdPaciente, "IdPaciente");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDANA_SEROLOGIA");

            entity.Property(e => e.IdAnaliticaSerologia).ValueGeneratedNever();
            entity.Property(e => e.Aso).HasColumnName("ASO");
            entity.Property(e => e.CmvigG).HasColumnName("CMVIgG");
            entity.Property(e => e.CmvigM).HasColumnName("CMVIgM");
            entity.Property(e => e.DengueIgg).HasColumnName("DengueIGG");
            entity.Property(e => e.DengueIgm).HasColumnName("DengueIGM");
            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.Fr).HasColumnName("FR");
            entity.Property(e => e.Herpes2Igg).HasColumnName("Herpes2IGG");
            entity.Property(e => e.Herpes2Igm).HasColumnName("Herpes2IGM");
            entity.Property(e => e.HerpesIgg).HasColumnName("HerpesIGG");
            entity.Property(e => e.HerpesIgm)
                .HasComment("Camps nous")
                .HasColumnName("HerpesIGM");
            entity.Property(e => e.LeptospiraIgg).HasColumnName("LeptospiraIGG");
            entity.Property(e => e.LeptospiraIgm).HasColumnName("LeptospiraIGM");
            entity.Property(e => e.MicoplasmaIgg).HasColumnName("MicoplasmaIGG");
            entity.Property(e => e.MicoplasmaIgm).HasColumnName("MicoplasmaIGM");
            entity.Property(e => e.NivelesRpr).HasColumnName("NivelesRPR");
            entity.Property(e => e.NivelesVdrl).HasColumnName("NivelesVDRL");
            entity.Property(e => e.Pcr).HasColumnName("PCR");
            entity.Property(e => e.Ppd).HasColumnName("PPD");
            entity.Property(e => e.QuantAgCmv).HasColumnName("QuantAgCMV");
            entity.Property(e => e.RubeolaIgg).HasColumnName("RubeolaIGG");
            entity.Property(e => e.RubeolaIgm).HasColumnName("RubeolaIGM");
            entity.Property(e => e.SifilisFtaabs).HasColumnName("SifilisFTAABS");
            entity.Property(e => e.SifilisRpr).HasColumnName("SifilisRPR");
            entity.Property(e => e.SifilisTpha).HasColumnName("SifilisTPHA");
            entity.Property(e => e.SifilisVdrl).HasColumnName("SifilisVDRL");
            entity.Property(e => e.VhaigG).HasColumnName("VHAIgG");
            entity.Property(e => e.VhaigM).HasColumnName("VHAIgM");
            entity.Property(e => e.VhbacHbcIgM).HasColumnName("VHBAcHBcIgM");
            entity.Property(e => e.VhbacHbcTotal).HasColumnName("VHBAcHBcTotal");
            entity.Property(e => e.VhbacHbe).HasColumnName("VHBAcHBe");
            entity.Property(e => e.VhbacHbs).HasColumnName("VHBAcHBs");
            entity.Property(e => e.VhbacHbsQuant).HasColumnName("VHBAcHBsQuant");
            entity.Property(e => e.VhbagHbe).HasColumnName("VHBAgHBe");
            entity.Property(e => e.VhbagHbs).HasColumnName("VHBAgHBs");
            entity.Property(e => e.VhbagHbsTestRapido).HasColumnName("VHBAgHBsTestRapido");
            entity.Property(e => e.Vhbdnavhb).HasColumnName("VHBDNAVHB");
            entity.Property(e => e.VhcacHcv).HasColumnName("VHCAcHCV");
            entity.Property(e => e.VhcacHcvconf).HasColumnName("VHCAcHCVConf");
            entity.Property(e => e.Vhcrnahcv).HasColumnName("VHCRNAHCV");
            entity.Property(e => e.Vhcrnaquant).HasColumnName("VHCRNAQuant");
            entity.Property(e => e.VhdacHdv).HasColumnName("VHDAcHDV");
            entity.Property(e => e.VihAdnproviral)
                .HasComment("PCR ADN proviral [M_POSITIVO_NEGATIVO_NOESPECIFICO]")
                .HasColumnName("VIH_ADNproviral");
            entity.Property(e => e.Vihelisa).HasColumnName("VIHElisa");
            entity.Property(e => e.Vihrapido).HasColumnName("VIHRapido");
            entity.Property(e => e.Vihwb).HasColumnName("VIHWB");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.AnaSerologia)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ANA_SEROLOGIA_FK00");
        });

        modelBuilder.Entity<AnalisisRebotesLinealPaciente>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AnalisisRebotesLinealPaciente");

            entity.Property(e => e.AdherenciaMaxima1)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMaxima_1");
            entity.Property(e => e.AdherenciaMaxima2)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMaxima_2");
            entity.Property(e => e.AdherenciaMaxima3)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMaxima_3");
            entity.Property(e => e.AdherenciaMaxima4)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMaxima_4");
            entity.Property(e => e.AdherenciaMaxima5)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMaxima_5");
            entity.Property(e => e.AdherenciaMinima1)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMinima_1");
            entity.Property(e => e.AdherenciaMinima2)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMinima_2");
            entity.Property(e => e.AdherenciaMinima3)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMinima_3");
            entity.Property(e => e.AdherenciaMinima4)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMinima_4");
            entity.Property(e => e.AdherenciaMinima5)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMinima_5");
            entity.Property(e => e.Alcohol).HasMaxLength(50);
            entity.Property(e => e.AnalisisCambio1).HasColumnName("AnalisisCambio_1");
            entity.Property(e => e.AnalisisCambio2)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_2");
            entity.Property(e => e.AnalisisCambio3)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_3");
            entity.Property(e => e.AnalisisCambio4)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_4");
            entity.Property(e => e.AnalisisCambio5)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_5");
            entity.Property(e => e.Cd4Basal).HasColumnName("CD4_Basal");
            entity.Property(e => e.CvAnterior1).HasColumnName("CV_Anterior_1");
            entity.Property(e => e.CvAnterior2).HasColumnName("CV_Anterior_2");
            entity.Property(e => e.CvAnterior3).HasColumnName("CV_Anterior_3");
            entity.Property(e => e.CvAnterior4).HasColumnName("CV_Anterior_4");
            entity.Property(e => e.CvAnterior5).HasColumnName("CV_Anterior_5");
            entity.Property(e => e.CvBasal).HasColumnName("CV_Basal");
            entity.Property(e => e.CvEvaluada1).HasColumnName("CV_Evaluada_1");
            entity.Property(e => e.CvEvaluada2).HasColumnName("CV_Evaluada_2");
            entity.Property(e => e.CvEvaluada3).HasColumnName("CV_Evaluada_3");
            entity.Property(e => e.CvEvaluada4).HasColumnName("CV_Evaluada_4");
            entity.Property(e => e.CvEvaluada5).HasColumnName("CV_Evaluada_5");
            entity.Property(e => e.CvbCvBasal).HasColumnName("cvbCV_Basal");
            entity.Property(e => e.CvbCvMenorIgual200).HasColumnName("cvbCV_MenorIgual200");
            entity.Property(e => e.CvbDiasHastaCvIndetectable).HasColumnName("cvbDiasHastaCV_Indetectable");
            entity.Property(e => e.CvbFechaCvBasal).HasColumnName("cvbFechaCV_Basal");
            entity.Property(e => e.CvbFechaCvbasalCvmin200).HasColumnName("cvbFechaCVBASAL_CVMin200");
            entity.Property(e => e.DepartamentoResidencia).HasMaxLength(50);
            entity.Property(e => e.DetalleCambioEsquema1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_1");
            entity.Property(e => e.DetalleCambioEsquema2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_2");
            entity.Property(e => e.DetalleCambioEsquema3)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_3");
            entity.Property(e => e.DetalleCambioEsquema4)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_4");
            entity.Property(e => e.DetalleCambioEsquema5)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_5");
            entity.Property(e => e.EnContextoDeProstitucion).HasColumnName("En Contexto de Prostitucion");
            entity.Property(e => e.EsquemaEnUltimaCita)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EstadoCivil).HasMaxLength(50);
            entity.Property(e => e.Etnia).HasMaxLength(50);
            entity.Property(e => e.EvaluadoEnDias1).HasColumnName("EvaluadoEn_Dias_1");
            entity.Property(e => e.EvaluadoEnDias2).HasColumnName("EvaluadoEn_Dias_2");
            entity.Property(e => e.EvaluadoEnDias3).HasColumnName("EvaluadoEn_Dias_3");
            entity.Property(e => e.EvaluadoEnDias4).HasColumnName("EvaluadoEn_Dias_4");
            entity.Property(e => e.EvaluadoEnDias5).HasColumnName("EvaluadoEn_Dias_5");
            entity.Property(e => e.ExtremaPobreza).HasColumnName("Extrema Pobreza");
            entity.Property(e => e.FamiliaConyuge).HasColumnName("Familia Conyuge");
            entity.Property(e => e.FamiliaMaternal).HasColumnName("Familia Maternal");
            entity.Property(e => e.FamiliaPaternal).HasColumnName("Familia Paternal");
            entity.Property(e => e.FechaCambio1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_1");
            entity.Property(e => e.FechaCambio2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_2");
            entity.Property(e => e.FechaCambio3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_3");
            entity.Property(e => e.FechaCambio4)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_4");
            entity.Property(e => e.FechaCambio5)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_5");
            entity.Property(e => e.FechaCargaViral1).HasColumnName("FechaCargaViral_1");
            entity.Property(e => e.FechaCargaViral2).HasColumnName("FechaCargaViral_2");
            entity.Property(e => e.FechaCargaViral3).HasColumnName("FechaCargaViral_3");
            entity.Property(e => e.FechaCargaViral4).HasColumnName("FechaCargaViral_4");
            entity.Property(e => e.FechaCargaViral5).HasColumnName("FechaCargaViral_5");
            entity.Property(e => e.FechaCargaViralAnterior1).HasColumnName("FechaCargaViralAnterior_1");
            entity.Property(e => e.FechaCargaViralAnterior2).HasColumnName("FechaCargaViralAnterior_2");
            entity.Property(e => e.FechaCargaViralAnterior3).HasColumnName("FechaCargaViralAnterior_3");
            entity.Property(e => e.FechaCargaViralAnterior4).HasColumnName("FechaCargaViralAnterior_4");
            entity.Property(e => e.FechaCargaViralAnterior5).HasColumnName("FechaCargaViralAnterior_5");
            entity.Property(e => e.FechaDiagnosticoVih).HasColumnName("FechaDiagnosticoVIH");
            entity.Property(e => e.FechaUltimaCv).HasColumnName("FechaUltimaCV");
            entity.Property(e => e.Genero).HasMaxLength(50);
            entity.Property(e => e.HogarDesintegrado).HasColumnName("Hogar Desintegrado");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ItrCvMenorIgual200).HasColumnName("itrCV_MenorIgual200");
            entity.Property(e => e.ItrDifItCvIndetectable).HasColumnName("itr_difIT_CV_Indetectable");
            entity.Property(e => e.ItrEstatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("itrEstatus");
            entity.Property(e => e.ItrFechaCvIndetectable).HasColumnName("itrFechaCV_Indetectable");
            entity.Property(e => e.ItrFechaInicioTratamiento).HasColumnName("itrFechaInicioTratamiento");
            entity.Property(e => e.MunicipioResidencia).HasMaxLength(50);
            entity.Property(e => e.NadieNinguno).HasColumnName("Nadie/Ninguno");
            entity.Property(e => e.Nhc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NHC");
            entity.Property(e => e.NivelEducativo).HasMaxLength(50);
            entity.Property(e => e.OrientacionSexual).HasMaxLength(50);
            entity.Property(e => e.PromAdherenciaEnPeriodo1)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAdherenciaEnPeriodo_1");
            entity.Property(e => e.PromAdherenciaEnPeriodo2)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAdherenciaEnPeriodo_2");
            entity.Property(e => e.PromAdherenciaEnPeriodo3)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAdherenciaEnPeriodo_3");
            entity.Property(e => e.PromAdherenciaEnPeriodo4)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAdherenciaEnPeriodo_4");
            entity.Property(e => e.PromAdherenciaEnPeriodo5)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAdherenciaEnPeriodo_5");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo1)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAutoAdherenciaEnPeriodo_1");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo2)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAutoAdherenciaEnPeriodo_2");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo3)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAutoAdherenciaEnPeriodo_3");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo4)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAutoAdherenciaEnPeriodo_4");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo5)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAutoAdherenciaEnPeriodo_5");
            entity.Property(e => e.RelacionPareja)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.RepitenciaEscolar).HasColumnName("Repitencia Escolar");
            entity.Property(e => e.Salario).HasMaxLength(50);
            entity.Property(e => e.Tabaco).HasMaxLength(50);
            entity.Property(e => e.TieneHijos)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.TipoIncremento1)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("TipoIncremento_1");
            entity.Property(e => e.TipoIncremento2)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("TipoIncremento_2");
            entity.Property(e => e.TipoIncremento3)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("TipoIncremento_3");
            entity.Property(e => e.TipoIncremento4)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("TipoIncremento_4");
            entity.Property(e => e.TipoIncremento5)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("TipoIncremento_5");
            entity.Property(e => e.TipoVivienda)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ViolenciaIntrafamiliar).HasColumnName("Violencia Intrafamiliar");
        });

        modelBuilder.Entity<AnalisisRebotesPaciente>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AnalisisRebotesPaciente");

            entity.Property(e => e.AdherenciaMaxima).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.AdherenciaMinima).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Alcohol).HasMaxLength(50);
            entity.Property(e => e.AnalisisCambio1).HasColumnName("AnalisisCambio_1");
            entity.Property(e => e.AnalisisCambio2)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_2");
            entity.Property(e => e.AnalisisCambio3)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_3");
            entity.Property(e => e.AnalisisCambio4)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_4");
            entity.Property(e => e.AnalisisCambio5)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_5");
            entity.Property(e => e.Cd4Basal).HasColumnName("CD4_Basal");
            entity.Property(e => e.CvAnterior).HasColumnName("CV_Anterior");
            entity.Property(e => e.CvBasal).HasColumnName("CV_Basal");
            entity.Property(e => e.CvReboteViral).HasColumnName("CV_ReboteViral");
            entity.Property(e => e.DepartamentoResidencia).HasMaxLength(50);
            entity.Property(e => e.DetalleCambioEsquema1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_1");
            entity.Property(e => e.DetalleCambioEsquema2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_2");
            entity.Property(e => e.DetalleCambioEsquema3)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_3");
            entity.Property(e => e.DetalleCambioEsquema4)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_4");
            entity.Property(e => e.DetalleCambioEsquema5)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_5");
            entity.Property(e => e.EsquemaEnUltimaCita)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EstadoCivil).HasMaxLength(50);
            entity.Property(e => e.Etnia).HasMaxLength(50);
            entity.Property(e => e.EvaluadoEnDias).HasColumnName("EvaluadoEn_Dias");
            entity.Property(e => e.FechaCambio1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_1");
            entity.Property(e => e.FechaCambio2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_2");
            entity.Property(e => e.FechaCambio3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_3");
            entity.Property(e => e.FechaCambio4)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_4");
            entity.Property(e => e.FechaCambio5)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_5");
            entity.Property(e => e.FechaDiagnosticoVih).HasColumnName("FechaDiagnosticoVIH");
            entity.Property(e => e.Genero).HasMaxLength(50);
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MunicipioResidencia).HasMaxLength(50);
            entity.Property(e => e.Nhc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NHC");
            entity.Property(e => e.NivelEducativo).HasMaxLength(50);
            entity.Property(e => e.OrientacionSexual).HasMaxLength(50);
            entity.Property(e => e.PromAdherenciaEnPeriodo).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.RelacionPareja)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Salario).HasMaxLength(50);
            entity.Property(e => e.Tabaco).HasMaxLength(50);
            entity.Property(e => e.TieneHijos)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.TipoIncremento)
                .HasMaxLength(25)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AnalisisRebotesParesPaciente>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AnalisisRebotesParesPaciente");

            entity.Property(e => e.AdherenciaMaxima).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.AdherenciaMinima).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Alcohol).HasMaxLength(50);
            entity.Property(e => e.AnalisisCambio1)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_1");
            entity.Property(e => e.AnalisisCambio2)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_2");
            entity.Property(e => e.AnalisisCambio3)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_3");
            entity.Property(e => e.AnalisisCambio4)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_4");
            entity.Property(e => e.AnalisisCambio5)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_5");
            entity.Property(e => e.Cd4Basal).HasColumnName("CD4_Basal");
            entity.Property(e => e.CvAnterior).HasColumnName("CV_Anterior");
            entity.Property(e => e.CvBasal).HasColumnName("CV_Basal");
            entity.Property(e => e.CvEvaluada).HasColumnName("CV_Evaluada");
            entity.Property(e => e.DepartamentoResidencia).HasMaxLength(50);
            entity.Property(e => e.DetalleCambioEsquema1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_1");
            entity.Property(e => e.DetalleCambioEsquema2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_2");
            entity.Property(e => e.DetalleCambioEsquema3)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_3");
            entity.Property(e => e.DetalleCambioEsquema4)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_4");
            entity.Property(e => e.DetalleCambioEsquema5)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_5");
            entity.Property(e => e.EnContextoDeProstitucion).HasColumnName("En Contexto de Prostitucion");
            entity.Property(e => e.EsquemaEnUltimaCita)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EstadoCivil).HasMaxLength(50);
            entity.Property(e => e.Etnia).HasMaxLength(50);
            entity.Property(e => e.EvaluadoEnDias).HasColumnName("EvaluadoEn_Dias");
            entity.Property(e => e.ExtremaPobreza).HasColumnName("Extrema Pobreza");
            entity.Property(e => e.FamiliaConyuge).HasColumnName("Familia Conyuge");
            entity.Property(e => e.FamiliaMaternal).HasColumnName("Familia Maternal");
            entity.Property(e => e.FamiliaPaternal).HasColumnName("Familia Paternal");
            entity.Property(e => e.FechaCambio1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_1");
            entity.Property(e => e.FechaCambio2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_2");
            entity.Property(e => e.FechaCambio3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_3");
            entity.Property(e => e.FechaCambio4)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_4");
            entity.Property(e => e.FechaCambio5)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_5");
            entity.Property(e => e.FechaDiagnosticoVih).HasColumnName("FechaDiagnosticoVIH");
            entity.Property(e => e.Genero).HasMaxLength(50);
            entity.Property(e => e.HogarDesintegrado).HasColumnName("Hogar Desintegrado");
            entity.Property(e => e.MunicipioResidencia).HasMaxLength(50);
            entity.Property(e => e.NadieNinguno).HasColumnName("Nadie/Ninguno");
            entity.Property(e => e.Nhc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NHC");
            entity.Property(e => e.NivelEducativo).HasMaxLength(50);
            entity.Property(e => e.OrientacionSexual).HasMaxLength(50);
            entity.Property(e => e.ParRebote)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PromAdherenciaEnPeriodo).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.RelacionPareja)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.RepitenciaEscolar).HasColumnName("Repitencia Escolar");
            entity.Property(e => e.Salario).HasMaxLength(50);
            entity.Property(e => e.Tabaco).HasMaxLength(50);
            entity.Property(e => e.TieneHijos)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.TipoIncremento)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.TipoVivienda)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ViolenciaIntrafamiliar).HasColumnName("Violencia Intrafamiliar");
        });

        modelBuilder.Entity<AnaseroMIdentidad>(entity =>
        {
            entity.HasKey(e => e.IdIdentidad)
                .HasName("aaaaaANASERO_M_IDENTIDAD_PK")
                .IsClustered(false);

            entity.ToTable("ANASERO_M_IDENTIDAD", tb => tb.HasComment("Mantenimiento Identidad, Identidad Parcial (a serologia)"));

            entity.Property(e => e.IdIdentidad).ValueGeneratedNever();
            entity.Property(e => e.NomIdentidad).HasMaxLength(50);
        });

        modelBuilder.Entity<BkCoorte>(entity =>
        {
            entity.HasKey(e => e.IdBkcoorte).HasName("PK__BK_Coort__2CBCFA71795F004C");

            entity.ToTable("BK_Coorte");

            entity.Property(e => e.IdBkcoorte).HasColumnName("IdBKCoorte");
            entity.Property(e => e.ColorMedicoNuevo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Color_Medico_Nuevo");
            entity.Property(e => e.FechaBk)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FechaBK");
            entity.Property(e => e.Medico)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MedicoNuevo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Medico_Nuevo");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<CambiosEsquema>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CambiosEsquema");

            entity.Property(e => e.AnalisisCambio)
                .HasMaxLength(35)
                .IsUnicode(false);
            entity.Property(e => e.DetalleCambioEsquema)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.Nhc)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<CargasVirale>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.IdPaciente, "IX_1").IsClustered();

            entity.Property(e => e.CvBasal).HasColumnName("CV_Basal");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
        });

        modelBuilder.Entity<CcMErrCausa>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CC_M_ERR_CAUSA");

            entity.Property(e => e.ErrCausa).HasMaxLength(50);
        });

        modelBuilder.Entity<CcMErrListum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CC_M_ERR_LISTA");

            entity.Property(e => e.ErrCode)
                .HasMaxLength(3)
                .IsFixedLength();
            entity.Property(e => e.IdErr).ValueGeneratedOnAdd();
            entity.Property(e => e.Inactivo).HasDefaultValue((byte)0);
        });

        modelBuilder.Entity<CcMErrStatus>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CC_M_ERR_STATUS");

            entity.Property(e => e.ErrStatus).HasMaxLength(50);
        });

        modelBuilder.Entity<CcPacErr>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CC_PAC_ERR");

            entity.HasIndex(e => e.IdPaciente, "Idx_CC_PAC_ERR_IdPaciente").IsClustered();

            entity.Property(e => e.Campo1).HasMaxLength(150);
            entity.Property(e => e.Campo2).HasMaxLength(150);
            entity.Property(e => e.Campo3).HasMaxLength(150);
            entity.Property(e => e.Campo4).HasMaxLength(150);
            entity.Property(e => e.Campo5).HasMaxLength(150);
            entity.Property(e => e.Campo6).HasMaxLength(150);
            entity.Property(e => e.Campo7).HasMaxLength(150);
            entity.Property(e => e.Campo8).HasMaxLength(150);
            entity.Property(e => e.Campo9).HasMaxLength(150);
            entity.Property(e => e.ErrCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.IdPacErr)
                .ValueGeneratedOnAdd()
                .HasColumnName("idPacErr");
            entity.Property(e => e.IdPaciente).HasColumnName("idPaciente");
            entity.Property(e => e.NomCampo1).HasMaxLength(150);
            entity.Property(e => e.NomCampo2).HasMaxLength(150);
            entity.Property(e => e.NomCampo3).HasMaxLength(150);
            entity.Property(e => e.NomCampo4).HasMaxLength(150);
            entity.Property(e => e.NomCampo5).HasMaxLength(150);
            entity.Property(e => e.NomCampo6).HasMaxLength(150);
            entity.Property(e => e.NomCampo7).HasMaxLength(150);
            entity.Property(e => e.NomCampo8).HasMaxLength(150);
            entity.Property(e => e.NomCampo9).HasMaxLength(150);
        });

        modelBuilder.Entity<CriteriosDefinicionGv>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CriteriosDefinicionGV");

            entity.Property(e => e.Genero)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.GrupoVulnerabilidad)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.IdPaciente).HasColumnName("Id_Paciente");
            entity.Property(e => e.NewGrupoVulnerabilidad)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("newGrupoVulnerabilidad");
            entity.Property(e => e.OrientacionSexual)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Date>(entity =>
        {
            entity.HasNoKey();
        });

        modelBuilder.Entity<Dato>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DATOS");

            entity.HasIndex(e => e.Nhc, "IX_DATOS");

            entity.Property(e => e.Nhc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<Dato1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Datos$");

            entity.Property(e => e.Nhc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<DatosPrueba>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Datos_prueba");

            entity.Property(e => e.Fecha)
                .HasMaxLength(23)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DetalleRebotesVirale>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.AdherenciaMaxima1)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMaxima_1");
            entity.Property(e => e.AdherenciaMaxima2)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMaxima_2");
            entity.Property(e => e.AdherenciaMaxima3)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMaxima_3");
            entity.Property(e => e.AdherenciaMaxima4)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMaxima_4");
            entity.Property(e => e.AdherenciaMaxima5)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMaxima_5");
            entity.Property(e => e.AdherenciaMinima1)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMinima_1");
            entity.Property(e => e.AdherenciaMinima2)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMinima_2");
            entity.Property(e => e.AdherenciaMinima3)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMinima_3");
            entity.Property(e => e.AdherenciaMinima4)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMinima_4");
            entity.Property(e => e.AdherenciaMinima5)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("AdherenciaMinima_5");
            entity.Property(e => e.CvAnterior1).HasColumnName("CV_Anterior_1");
            entity.Property(e => e.CvAnterior2).HasColumnName("CV_Anterior_2");
            entity.Property(e => e.CvAnterior3).HasColumnName("CV_Anterior_3");
            entity.Property(e => e.CvAnterior4).HasColumnName("CV_Anterior_4");
            entity.Property(e => e.CvAnterior5).HasColumnName("CV_Anterior_5");
            entity.Property(e => e.CvEvaluada1).HasColumnName("CV_Evaluada_1");
            entity.Property(e => e.CvEvaluada2).HasColumnName("CV_Evaluada_2");
            entity.Property(e => e.CvEvaluada3).HasColumnName("CV_Evaluada_3");
            entity.Property(e => e.CvEvaluada4).HasColumnName("CV_Evaluada_4");
            entity.Property(e => e.CvEvaluada5).HasColumnName("CV_Evaluada_5");
            entity.Property(e => e.EvaluadoEnDias1).HasColumnName("EvaluadoEn_Dias_1");
            entity.Property(e => e.EvaluadoEnDias2).HasColumnName("EvaluadoEn_Dias_2");
            entity.Property(e => e.EvaluadoEnDias3).HasColumnName("EvaluadoEn_Dias_3");
            entity.Property(e => e.EvaluadoEnDias4).HasColumnName("EvaluadoEn_Dias_4");
            entity.Property(e => e.EvaluadoEnDias5).HasColumnName("EvaluadoEn_Dias_5");
            entity.Property(e => e.FechaCargaViral1).HasColumnName("FechaCargaViral_1");
            entity.Property(e => e.FechaCargaViral2).HasColumnName("FechaCargaViral_2");
            entity.Property(e => e.FechaCargaViral3).HasColumnName("FechaCargaViral_3");
            entity.Property(e => e.FechaCargaViral4).HasColumnName("FechaCargaViral_4");
            entity.Property(e => e.FechaCargaViral5).HasColumnName("FechaCargaViral_5");
            entity.Property(e => e.FechaCargaViralAnterior1).HasColumnName("FechaCargaViralAnterior_1");
            entity.Property(e => e.FechaCargaViralAnterior2).HasColumnName("FechaCargaViralAnterior_2");
            entity.Property(e => e.FechaCargaViralAnterior3).HasColumnName("FechaCargaViralAnterior_3");
            entity.Property(e => e.FechaCargaViralAnterior4).HasColumnName("FechaCargaViralAnterior_4");
            entity.Property(e => e.FechaCargaViralAnterior5).HasColumnName("FechaCargaViralAnterior_5");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.IdPaciente).HasColumnName("Id_Paciente");
            entity.Property(e => e.PromAdherenciaEnPeriodo1)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAdherenciaEnPeriodo_1");
            entity.Property(e => e.PromAdherenciaEnPeriodo2)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAdherenciaEnPeriodo_2");
            entity.Property(e => e.PromAdherenciaEnPeriodo3)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAdherenciaEnPeriodo_3");
            entity.Property(e => e.PromAdherenciaEnPeriodo4)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAdherenciaEnPeriodo_4");
            entity.Property(e => e.PromAdherenciaEnPeriodo5)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAdherenciaEnPeriodo_5");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo1)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAutoAdherenciaEnPeriodo_1");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo2)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAutoAdherenciaEnPeriodo_2");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo3)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAutoAdherenciaEnPeriodo_3");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo4)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAutoAdherenciaEnPeriodo_4");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo5)
                .HasColumnType("decimal(8, 4)")
                .HasColumnName("PromAutoAdherenciaEnPeriodo_5");
            entity.Property(e => e.TipoIncremento1)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("TipoIncremento_1");
            entity.Property(e => e.TipoIncremento2)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("TipoIncremento_2");
            entity.Property(e => e.TipoIncremento3)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("TipoIncremento_3");
            entity.Property(e => e.TipoIncremento4)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("TipoIncremento_4");
            entity.Property(e => e.TipoIncremento5)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("TipoIncremento_5");
        });

        modelBuilder.Entity<DimFecha>(entity =>
        {
            entity.HasKey(e => e.IdFecha).HasFillFactor(90);

            entity.ToTable("Dim_Fecha");

            entity.Property(e => e.IdFecha).HasColumnName("Id_Fecha");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.Day)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DayOfWeek)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.DaySuffix)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.IdCircuito).HasColumnName("Id_Circuito");
            entity.Property(e => e.Month)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonthName)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.Nhc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("NHC");
            entity.Property(e => e.QuarterName)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.StandardDate)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Year)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Duplicado>(entity =>
        {
            entity.HasKey(e => e.Idauto);

            entity.Property(e => e.Idauto).HasColumnName("idauto");
            entity.Property(e => e.Cedula).HasMaxLength(50);
            entity.Property(e => e.DeptoNacimiento)
                .HasMaxLength(250)
                .HasColumnName("Depto_Nacimiento");
            entity.Property(e => e.DeptoResidencia)
                .HasMaxLength(250)
                .HasColumnName("Depto_Residencia");
            entity.Property(e => e.Direccion).HasMaxLength(255);
            entity.Property(e => e.Fecha1visita)
                .HasColumnType("datetime")
                .HasColumnName("fecha1visita");
            entity.Property(e => e.Fechanacimiento).HasColumnType("datetime");
            entity.Property(e => e.Idmangua)
                .HasMaxLength(50)
                .HasColumnName("idmangua");
            entity.Property(e => e.Idpaciente).HasColumnName("idpaciente");
            entity.Property(e => e.Medico)
                .HasMaxLength(50)
                .HasColumnName("medico");
            entity.Property(e => e.MunicipioNacimiento)
                .HasMaxLength(50)
                .HasColumnName("Municipio_Nacimiento");
            entity.Property(e => e.MunicipioResidencia).HasMaxLength(250);
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("nhc");
            entity.Property(e => e.NumConsejeria).HasMaxLength(250);
            entity.Property(e => e.NumHospitalaria).HasMaxLength(250);
            entity.Property(e => e.PaisNacimiento)
                .HasMaxLength(250)
                .HasColumnName("Pais_nacimiento");
            entity.Property(e => e.PrimerApellido).HasMaxLength(250);
            entity.Property(e => e.PrimerNombre)
                .HasMaxLength(250)
                .HasColumnName("primerNombre");
            entity.Property(e => e.SegundoApellido).HasMaxLength(250);
            entity.Property(e => e.SegundoNombre).HasMaxLength(250);
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.TelefonoFijo).HasMaxLength(250);
            entity.Property(e => e.TelefonoMovil).HasMaxLength(250);
            entity.Property(e => e.Uai)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("uai");
            entity.Property(e => e.Ultimavisita).HasColumnType("datetime");
        });

        modelBuilder.Entity<EnfermedadPac>(entity =>
        {
            entity.HasKey(e => e.IdEnfermedadPaciente)
                .HasName("aaaaaENFERMEDAD_PAC_PK")
                .IsClustered(false);

            entity.ToTable("ENFERMEDAD_PAC", tb => tb.HasComment("Datos de las enfermedades del paciente"));

            entity.HasIndex(e => e.IdPaciente, "PAC_IDENFERMEDAD_PAC");

            entity.Property(e => e.IdEnfermedadPaciente).ValueGeneratedNever();
            entity.Property(e => e.Enfermedad).HasMaxLength(20);
            entity.Property(e => e.FechaEnfermedad).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.NomEnfermedad).HasMaxLength(250);
            entity.Property(e => e.TipoEnfermedad).HasComment("1:Definitoria, 2:Relacionada, 3:General");
            entity.Property(e => e.Tratada).HasComment("Si, No, NC, Missing");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.EnfermedadPacs)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ENFERMEDAD_PAC_FK00");
        });

        modelBuilder.Entity<EsquemaCorrecto>(entity =>
        {
            entity.HasKey(e => e.IdEsquema)
                .HasName("aaaaaESQUEMA_CORRECTO_PK")
                .IsClustered(false);

            entity.ToTable("ESQUEMA_CORRECTO", tb => tb.HasComment("Mantenimiento combinación ARVs que forman pautas correctas"));

            entity.HasIndex(e => e.IdEsquema, "IdEsquema");

            entity.Property(e => e.Arv1)
                .HasMaxLength(50)
                .HasColumnName("ARV1");
            entity.Property(e => e.Arv2)
                .HasMaxLength(50)
                .HasColumnName("ARV2");
            entity.Property(e => e.Arv3)
                .HasMaxLength(50)
                .HasColumnName("ARV3");
            entity.Property(e => e.NomEsquema).HasMaxLength(50);
        });

        modelBuilder.Entity<EsquemaCorrecto1>(entity =>
        {
            entity.HasKey(e => e.IdEsquema)
                .HasName("aaaaaESQUEMA_CORRECTO11_PK")
                .IsClustered(false);

            entity.ToTable("ESQUEMA_CORRECTO1", tb => tb.HasComment("Mantenimiento combinación ARVs que forman pautas correctas"));

            entity.HasIndex(e => e.IdEsquema, "IdEsquema");

            entity.Property(e => e.Arv1)
                .HasMaxLength(50)
                .HasColumnName("ARV1");
            entity.Property(e => e.Arv2)
                .HasMaxLength(50)
                .HasColumnName("ARV2");
            entity.Property(e => e.Arv3)
                .HasMaxLength(50)
                .HasColumnName("ARV3");
            entity.Property(e => e.NomEsquema).HasMaxLength(50);
        });

        modelBuilder.Entity<EstudioCambiosEsquema>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("EstudioCambiosEsquema");

            entity.Property(e => e.AnalisisCambio1)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_1");
            entity.Property(e => e.AnalisisCambio2)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_2");
            entity.Property(e => e.AnalisisCambio3)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_3");
            entity.Property(e => e.AnalisisCambio4)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_4");
            entity.Property(e => e.AnalisisCambio5)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_5");
            entity.Property(e => e.AnalisisCambio6)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_6");
            entity.Property(e => e.AnalisisCambio7)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_7");
            entity.Property(e => e.AnalisisCambio8)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_8");
            entity.Property(e => e.DetalleCambioEsquema1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_1");
            entity.Property(e => e.DetalleCambioEsquema2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_2");
            entity.Property(e => e.DetalleCambioEsquema3)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_3");
            entity.Property(e => e.DetalleCambioEsquema4)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_4");
            entity.Property(e => e.DetalleCambioEsquema5)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_5");
            entity.Property(e => e.DetalleCambioEsquema6)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_6");
            entity.Property(e => e.DetalleCambioEsquema7)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_7");
            entity.Property(e => e.DetalleCambioEsquema8)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_8");
            entity.Property(e => e.EstatusCambio1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_1");
            entity.Property(e => e.EstatusCambio2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_2");
            entity.Property(e => e.EstatusCambio3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_3");
            entity.Property(e => e.EstatusCambio4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_4");
            entity.Property(e => e.EstatusCambio5)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_5");
            entity.Property(e => e.EstatusCambio6)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_6");
            entity.Property(e => e.EstatusCambio7)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_7");
            entity.Property(e => e.EstatusCambio8)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_8");
            entity.Property(e => e.FechaCambio1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_1");
            entity.Property(e => e.FechaCambio2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_2");
            entity.Property(e => e.FechaCambio3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_3");
            entity.Property(e => e.FechaCambio4)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_4");
            entity.Property(e => e.FechaCambio5)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_5");
            entity.Property(e => e.FechaCambio6)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_6");
            entity.Property(e => e.FechaCambio7)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_7");
            entity.Property(e => e.FechaCambio8)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_8");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.Nhc)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<ExpAlteracion>(entity =>
        {
            entity.HasKey(e => e.IdAlteracionPaciente)
                .HasName("aaaaaEXP_ALTERACION_PK")
                .IsClustered(false);

            entity.ToTable("EXP_ALTERACION");

            entity.HasIndex(e => e.IdExploracionPaciente, "EXPLORACIONEXP_ALTERACION");

            entity.HasIndex(e => e.IdAlteracion, "EXP_M_ALTERACIONESEXP_ALTERACION");

            entity.Property(e => e.IdAlteracionPaciente).ValueGeneratedNever();
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdAlteracionNavigation).WithMany(p => p.ExpAlteracions)
                .HasForeignKey(d => d.IdAlteracion)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("EXP_ALTERACION_FK00");

            entity.HasOne(d => d.IdExploracionPacienteNavigation).WithMany(p => p.ExpAlteracions)
                .HasForeignKey(d => d.IdExploracionPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("EXP_ALTERACION_FK01");
        });

        modelBuilder.Entity<ExpMAlteracione>(entity =>
        {
            entity.HasKey(e => e.IdAlteraciones)
                .HasName("aaaaaEXP_M_ALTERACIONES_PK")
                .IsClustered(false);

            entity.ToTable("EXP_M_ALTERACIONES", tb => tb.HasComment("Mantenimiento alteraciones en exploracion fisica"));

            entity.HasIndex(e => e.Tipo, "EXPLORACIONALTERACIONES");

            entity.Property(e => e.IdAlteraciones).ValueGeneratedNever();
            entity.Property(e => e.NomAlteraciones).HasMaxLength(50);

            entity.HasOne(d => d.TipoNavigation).WithMany(p => p.ExpMAlteraciones)
                .HasForeignKey(d => d.Tipo)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("EXP_M_ALTERACIONES_FK00");
        });

        modelBuilder.Entity<ExpMTipoexploracion>(entity =>
        {
            entity.HasKey(e => e.IdExploracion)
                .HasName("aaaaaEXP_M_TIPOEXPLORACION_PK")
                .IsClustered(false);

            entity.ToTable("EXP_M_TIPOEXPLORACION", tb => tb.HasComment("Mantenimiento tipos de exploraciones físicas"));

            entity.Property(e => e.IdExploracion).ValueGeneratedNever();
            entity.Property(e => e.NomExploracion).HasMaxLength(50);
        });

        modelBuilder.Entity<ExpOtraAlteracion>(entity =>
        {
            entity.HasKey(e => e.IdOtraAlteracionPaciente)
                .HasName("aaaaaEXP_OTRA_ALTERACION_PK")
                .IsClustered(false);

            entity.ToTable("EXP_OTRA_ALTERACION");

            entity.HasIndex(e => e.IdExploracionPaciente, "EXPLORACIONEXP_OTRA_ALTERACION");

            entity.HasIndex(e => e.IdExploracion, "EXP_M_TIPOEXPLORACIONEXP_OTRA_ALTERACION");

            entity.Property(e => e.IdOtraAlteracionPaciente).ValueGeneratedNever();
            entity.Property(e => e.Descripcion).HasColumnType("ntext");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdExploracionNavigation).WithMany(p => p.ExpOtraAlteracions)
                .HasForeignKey(d => d.IdExploracion)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("EXP_OTRA_ALTERACION_FK00");

            entity.HasOne(d => d.IdExploracionPacienteNavigation).WithMany(p => p.ExpOtraAlteracions)
                .HasForeignKey(d => d.IdExploracionPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("EXP_OTRA_ALTERACION_FK01");
        });

        modelBuilder.Entity<Exploracion>(entity =>
        {
            entity.HasKey(e => e.IdExploracionPaciente)
                .HasName("aaaaaEXPLORACION_PK")
                .IsClustered(false);

            entity.ToTable("EXPLORACION", tb => tb.HasComment("Datos de las exploraciones físicas"));

            entity.HasIndex(e => e.IdPaciente, "PAC_IDEXPLORACION");

            entity.Property(e => e.IdExploracionPaciente).ValueGeneratedNever();
            entity.Property(e => e.Alteraciones).HasColumnType("ntext");
            entity.Property(e => e.FechaExploracionFisica).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.Exploracions)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("EXPLORACION_FK00");
        });

        modelBuilder.Entity<FechaPrimeraMuestraMangua>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FechaPrimeraMuestra_MANGUA");

            entity.Property(e => e.FechaPrimeraMuestra).HasColumnType("datetime");
            entity.Property(e => e.IdFechaPrimeraMuestra)
                .ValueGeneratedOnAdd()
                .HasColumnName("Id_FechaPrimeraMuestra");
        });

        modelBuilder.Entity<Gestacion>(entity =>
        {
            entity.HasKey(e => e.IdGestacion)
                .HasName("aaaaaGESTACION_PK")
                .IsClustered(false);

            entity.ToTable("GESTACION", tb => tb.HasComment("Datos de gestacion"));

            entity.Property(e => e.IdGestacion)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla [GESTACION]");
            entity.Property(e => e.CantidadNinos).HasComment("Cantidad de niños nacido");
            entity.Property(e => e.ConsumoAlcohol).HasComment("Consumo alcohol en gestación [M_SINONC]");
            entity.Property(e => e.ConsumoDroga).HasComment("Consumo de droga en gestación [M_SINONC]");
            entity.Property(e => e.ConsumoTabaco).HasComment("Consumo de tabaco en gestación [M_SINONC]");
            entity.Property(e => e.ControlPrenatal).HasComment("Control prenanat durante la gestación [M_SINONC]");
            entity.Property(e => e.FechaFinGestacion)
                .HasComment("Fecha fin embarazo")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaInicioEstimada).HasComment("Marcar si fechade de inicio de gestación esta estimada");
            entity.Property(e => e.FechaInicioGestacion)
                .HasComment("Fecha inicio embarazo")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaUltimaRegla)
                .HasComment("Fecha última regla")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaUltimaReglaCorr)
                .HasComment("Fecha corregida de última regla")
                .HasColumnType("datetime");
            entity.Property(e => e.IdPaciente).HasComment("Identificador del paciente, tabla [PAC_ID]");
            entity.Property(e => e.LugarFinGestacon).HasComment("Lugar finalización de gestación [GESTACION_M_LUGAR_FIN]");
            entity.Property(e => e.MotivoInterrupcion).HasComment("Motivo interrupción voluntaria del embarazo [GESTACION_M_MOTIVO_INTERRUPCION]");
            entity.Property(e => e.NumCigarillos).HasComment("Numero de cigarillos per día");
            entity.Property(e => e.PesoPregest).HasComment("Peso habitual fuera de la gestación");
            entity.Property(e => e.ResultadoEmbarazo).HasComment("Resultado del embarazo [GESTACION_M_RESULTADO_EMBARAZO]");

            entity.HasOne(d => d.ConsumoAlcoholNavigation).WithMany(p => p.GestacionConsumoAlcoholNavigations)
                .HasForeignKey(d => d.ConsumoAlcohol)
                .HasConstraintName("GESTACION_FK04");

            entity.HasOne(d => d.ConsumoDrogaNavigation).WithMany(p => p.GestacionConsumoDrogaNavigations)
                .HasForeignKey(d => d.ConsumoDroga)
                .HasConstraintName("GESTACION_FK05");

            entity.HasOne(d => d.ConsumoTabacoNavigation).WithMany(p => p.GestacionConsumoTabacoNavigations)
                .HasForeignKey(d => d.ConsumoTabaco)
                .HasConstraintName("GESTACION_FK07");

            entity.HasOne(d => d.ControlPrenatalNavigation).WithMany(p => p.GestacionControlPrenatalNavigations)
                .HasForeignKey(d => d.ControlPrenatal)
                .HasConstraintName("GESTACION_FK06");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.Gestacions)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GESTACION_FK00");

            entity.HasOne(d => d.LugarFinGestaconNavigation).WithMany(p => p.Gestacions)
                .HasForeignKey(d => d.LugarFinGestacon)
                .HasConstraintName("GESTACION_FK03");

            entity.HasOne(d => d.MotivoInterrupcionNavigation).WithMany(p => p.Gestacions)
                .HasForeignKey(d => d.MotivoInterrupcion)
                .HasConstraintName("GESTACION_FK02");

            entity.HasOne(d => d.ResultadoEmbarazoNavigation).WithMany(p => p.Gestacions)
                .HasForeignKey(d => d.ResultadoEmbarazo)
                .HasConstraintName("GESTACION_FK01");
        });

        modelBuilder.Entity<GestacionAlcDroga>(entity =>
        {
            entity.HasKey(e => e.IdGestacionAlcDroga)
                .HasName("aaaaaGESTACION_ALC_DROGA_PK")
                .IsClustered(false);

            entity.ToTable("GESTACION_ALC_DROGA", tb => tb.HasComment("Datos de consumo alcohol o drogas durante gestacion"));

            entity.Property(e => e.IdGestacionAlcDroga)
                .ValueGeneratedNever()
                .HasComment("Identificador de tabla [GESTACION_ALC_DROGA]");
            entity.Property(e => e.Alcohol).HasComment("Alcohol o no (1/0)");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.IdDroga).HasComment("Tipo de Droga, tabla [PAC_M_DROGA]");
            entity.Property(e => e.IdGestacion).HasComment("Identificfdor de tabla [GESTACION]");
            entity.Property(e => e.SemanaFin).HasComment("Semana de fin de consumo");
            entity.Property(e => e.SemanaInicio).HasComment("Semana de inicio de consumo");

            entity.HasOne(d => d.IdDrogaNavigation).WithMany(p => p.GestacionAlcDrogas)
                .HasForeignKey(d => d.IdDroga)
                .HasConstraintName("GESTACION_ALC_DROGA_FK01");

            entity.HasOne(d => d.IdGestacionNavigation).WithMany(p => p.GestacionAlcDrogas)
                .HasForeignKey(d => d.IdGestacion)
                .HasConstraintName("GESTACION_ALC_DROGA_FK00");
        });

        modelBuilder.Entity<GestacionHistorium>(entity =>
        {
            entity.HasKey(e => e.IdPaciente)
                .HasName("aaaaaGESTACION_HISTORIA_PK")
                .IsClustered(false);

            entity.ToTable("GESTACION_HISTORIA", tb => tb.HasComment("Datos de historia de gestacion. Datos basales para mujeres."));

            entity.Property(e => e.IdPaciente)
                .ValueGeneratedNever()
                .HasComment("Identificador del paciente, tabla [PAC_ID]");
            entity.Property(e => e.FechaHistoriaGestacion).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.NumAbortos).HasComment("Número de abortos");
            entity.Property(e => e.NumGestacionesTermino).HasComment("Número de gestaciones a término");
            entity.Property(e => e.NumNacidosVivos).HasComment("Número de recién nacidos vivos");
            entity.Property(e => e.NumPrematuros).HasComment("Número de prematuros");
            entity.Property(e => e.NumProductosCocepcion).HasComment("Número de productos de concepción");

            entity.HasOne(d => d.IdPacienteNavigation).WithOne(p => p.GestacionHistorium)
                .HasForeignKey<GestacionHistorium>(d => d.IdPaciente)
                .HasConstraintName("GESTACION_HISTORIA_FK00");
        });

        modelBuilder.Entity<GestacionMLugarFin>(entity =>
        {
            entity.HasKey(e => e.IdLugarFin)
                .HasName("aaaaaGESTACION_M_LUGAR_FIN_PK")
                .IsClustered(false);

            entity.ToTable("GESTACION_M_LUGAR_FIN", tb => tb.HasComment("Categorias para [GESTACION].[LugarFinGestacon]"));

            entity.Property(e => e.IdLugarFin).ValueGeneratedNever();
            entity.Property(e => e.NomLugarFin).HasMaxLength(50);
        });

        modelBuilder.Entity<GestacionMMotivoInterrupcion>(entity =>
        {
            entity.HasKey(e => e.IdMotivoInterrupcion)
                .HasName("aaaaaGESTACION_M_MOTIVO_INTERRUPCION_PK")
                .IsClustered(false);

            entity.ToTable("GESTACION_M_MOTIVO_INTERRUPCION", tb => tb.HasComment("Categorias para [GESTACION].[MotivoInterrupcion]"));

            entity.Property(e => e.IdMotivoInterrupcion).ValueGeneratedNever();
            entity.Property(e => e.NomMotivoInterrupcion).HasMaxLength(50);
        });

        modelBuilder.Entity<GestacionMResultadoEmbarazo>(entity =>
        {
            entity.HasKey(e => e.IdResultadoEmbarazo)
                .HasName("aaaaaGESTACION_M_RESULTADO_EMBARAZO_PK")
                .IsClustered(false);

            entity.ToTable("GESTACION_M_RESULTADO_EMBARAZO", tb => tb.HasComment("Categorias para [GESTACION].[ResultadoEmbarazo]"));

            entity.Property(e => e.IdResultadoEmbarazo).ValueGeneratedNever();
            entity.Property(e => e.NomResultadoEmbarazo).HasMaxLength(50);
        });

        modelBuilder.Entity<HistoriaCambio>(entity =>
        {
            entity.HasKey(e => e.IdHistoriaCambios)
                .HasName("aaaaaHISTORIA_CAMBIOS_PK")
                .IsClustered(false);

            entity.ToTable("HISTORIA_CAMBIOS");

            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.Valor).HasMaxLength(100);

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.HistoriaCambios)
                .HasForeignKey(d => d.IdPaciente)
                .HasConstraintName("HISTORIA_CAMBIOS_FK00");
        });

        modelBuilder.Entity<Imagen>(entity =>
        {
            entity.HasKey(e => e.IdImagenPaciente)
                .HasName("aaaaaIMAGEN_PK")
                .IsClustered(false);

            entity.ToTable("IMAGEN", tb => tb.HasComment("Datos imágenes del paciente"));

            entity.HasIndex(e => e.TipoImagen, "IMAGENIMAGEN_PACIENTE");

            entity.HasIndex(e => e.ValorImagen, "NANRIMAGEN_PACIENTE");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDIMAGEN");

            entity.Property(e => e.IdImagenPaciente).ValueGeneratedNever();
            entity.Property(e => e.Alteracion).HasColumnType("ntext");
            entity.Property(e => e.FechaImagen).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.Imagens)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("IMAGEN_FK02");

            entity.HasOne(d => d.TipoImagenNavigation).WithMany(p => p.Imagens)
                .HasForeignKey(d => d.TipoImagen)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("IMAGEN_FK00");

            entity.HasOne(d => d.ValorImagenNavigation).WithMany(p => p.Imagens)
                .HasForeignKey(d => d.ValorImagen)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("IMAGEN_FK01");
        });

        modelBuilder.Entity<ImgMImagen>(entity =>
        {
            entity.HasKey(e => e.IdImagen)
                .HasName("aaaaaIMG_M_IMAGEN_PK")
                .IsClustered(false);

            entity.ToTable("IMG_M_IMAGEN", tb => tb.HasComment("Mantenimiento tipos de imágenes"));

            entity.Property(e => e.IdImagen).ValueGeneratedNever();
            entity.Property(e => e.NomImagen).HasMaxLength(50);
        });

        modelBuilder.Entity<Ingreso>(entity =>
        {
            entity.HasKey(e => e.IdIngreso)
                .HasName("aaaaaINGRESO_PK")
                .IsClustered(false);

            entity.ToTable("INGRESO", tb => tb.HasComment("Datos ingresos del paciente"));

            entity.HasIndex(e => e.ReferidoA, "HOSPITALINGRESO");

            entity.HasIndex(e => e.MotivoAlta, "INGRESO_M_MOTIVOALTAINGRESO");

            entity.HasIndex(e => e.ReferidoDesde, "M_HOSPITALINGRESO");

            entity.HasIndex(e => e.MotivoVih, "M_SINONCINGRESO");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDINGRESO");

            entity.Property(e => e.IdIngreso).ValueGeneratedNever();
            entity.Property(e => e.DiagnosticoAlta).HasMaxLength(20);
            entity.Property(e => e.DiagnosticoIngreso).HasMaxLength(20);
            entity.Property(e => e.FechaAltaIngreso).HasColumnType("datetime");
            entity.Property(e => e.FechaIngreso).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.MotivoIngreso).HasMaxLength(250);
            entity.Property(e => e.MotivoVih).HasColumnName("MotivoVIH");
            entity.Property(e => e.NomDiagnosticoAlta).HasMaxLength(250);
            entity.Property(e => e.NomDiagnosticoIngreso).HasMaxLength(250);

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.Ingresos)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("INGRESO_FK01");
        });

        modelBuilder.Entity<IngresoMMotivoaltum>(entity =>
        {
            entity.HasKey(e => e.IdMotivoAlta)
                .HasName("aaaaaINGRESO_M_MOTIVOALTA_PK")
                .IsClustered(false);

            entity.ToTable("INGRESO_M_MOTIVOALTA", tb => tb.HasComment("Mantenimiento motivo alta del ingreso"));

            entity.Property(e => e.IdMotivoAlta).ValueGeneratedNever();
            entity.Property(e => e.NomMotivoAlta).HasMaxLength(50);
        });

        modelBuilder.Entity<It>(entity =>
        {
            entity.HasKey(e => e.IdIts)
                .HasName("aaaaaITS_PK")
                .IsClustered(false);

            entity.ToTable("ITS", tb => tb.HasComment("Datos de las ITSs del paciente"));

            entity.HasIndex(e => e.AgenteIts, "ITS_M_AGENTEITS");

            entity.HasIndex(e => e.SindromeIts, "ITS_M_SINDROMEITS");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDITS");

            entity.Property(e => e.IdIts)
                .ValueGeneratedNever()
                .HasColumnName("IdITS");
            entity.Property(e => e.AgenteIts)
                .HasComment("m")
                .HasColumnName("AgenteITS");
            entity.Property(e => e.FechaIts)
                .HasColumnType("datetime")
                .HasColumnName("FechaITS");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.SindromeIts)
                .HasComment("m")
                .HasColumnName("SindromeITS");
            entity.Property(e => e.Tratado).HasComment("si o no");

            entity.HasOne(d => d.AgenteItsNavigation).WithMany(p => p.Its)
                .HasForeignKey(d => d.AgenteIts)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ITS_FK00");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.Its)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ITS_FK02");

            entity.HasOne(d => d.SindromeItsNavigation).WithMany(p => p.Its)
                .HasForeignKey(d => d.SindromeIts)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ITS_FK01");
        });

        modelBuilder.Entity<ItsMAgente>(entity =>
        {
            entity.HasKey(e => e.IdAgenteIts)
                .HasName("aaaaaITS_M_AGENTE_PK")
                .IsClustered(false);

            entity.ToTable("ITS_M_AGENTE", tb => tb.HasComment("Mantenimiento agentes de ITSs"));

            entity.Property(e => e.IdAgenteIts)
                .ValueGeneratedNever()
                .HasColumnName("IdAgenteITS");
            entity.Property(e => e.NomAgenteIts)
                .HasMaxLength(255)
                .HasColumnName("NomAgenteITS");
        });

        modelBuilder.Entity<ItsMSindrome>(entity =>
        {
            entity.HasKey(e => e.IdSindromeIts)
                .HasName("aaaaaITS_M_SINDROME_PK")
                .IsClustered(false);

            entity.ToTable("ITS_M_SINDROME", tb => tb.HasComment("Mantenimiento Síndromes ITSs"));

            entity.Property(e => e.IdSindromeIts)
                .ValueGeneratedNever()
                .HasColumnName("IdSindromeITS");
            entity.Property(e => e.NomSindromeIts)
                .HasMaxLength(255)
                .HasColumnName("NomSindromeITS");
        });

        modelBuilder.Entity<ListaAdherencia>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Adherencia).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.AutoAdherencia)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.IdAutoAdherencia).HasColumnName("Id_AutoAdherencia");
            entity.Property(e => e.IdPaciente).HasColumnName("Id_Paciente");
            entity.Property(e => e.Nhc)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<ListaAnaBioquimicaMangua>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ListaAnaBioquimica_MANGUA");

            entity.Property(e => e.Bbssdirecta).HasColumnName("BBSSDirecta");
            entity.Property(e => e.Bbssindirecta).HasColumnName("BBSSIndirecta");
            entity.Property(e => e.Bbsstotal).HasColumnName("BBSSTotal");
            entity.Property(e => e.Bun).HasColumnName("BUN");
            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.Ggt).HasColumnName("GGT");
            entity.Property(e => e.IdListaAnaBioquimica)
                .ValueGeneratedOnAdd()
                .HasColumnName("Id_ListaAnaBioquimica");
            entity.Property(e => e.Tgo).HasColumnName("TGO");
        });

        modelBuilder.Entity<ListaAnaHematologiaMangua>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ListaAnaHematologia_MANGUA");

            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.IdListaAnaHematologia)
                .ValueGeneratedOnAdd()
                .HasColumnName("Id_ListaAnaHematologia");
            entity.Property(e => e.Vcm).HasColumnName("VCM");
        });

        modelBuilder.Entity<ListaCambiosEsquema>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ListaCambiosEsquema");

            entity.Property(e => e.AnalisisCambio1)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_1");
            entity.Property(e => e.AnalisisCambio2)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_2");
            entity.Property(e => e.AnalisisCambio3)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_3");
            entity.Property(e => e.AnalisisCambio4)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_4");
            entity.Property(e => e.AnalisisCambio5)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_5");
            entity.Property(e => e.DetalleCambioEsquema1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_1");
            entity.Property(e => e.DetalleCambioEsquema2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_2");
            entity.Property(e => e.DetalleCambioEsquema3)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_3");
            entity.Property(e => e.DetalleCambioEsquema4)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_4");
            entity.Property(e => e.DetalleCambioEsquema5)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_5");
            entity.Property(e => e.FechaCambio1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_1");
            entity.Property(e => e.FechaCambio2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_2");
            entity.Property(e => e.FechaCambio3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_3");
            entity.Property(e => e.FechaCambio4)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_4");
            entity.Property(e => e.FechaCambio5)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_5");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.Nhc)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<ListaCargaViralMangua>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ListaCargaViral_MANGUA");

            entity.Property(e => e.IdListaCargaViral)
                .ValueGeneratedOnAdd()
                .HasColumnName("Id_ListaCargaViral");
            entity.Property(e => e.NoCargaViral1)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("NoCargaViral_1");
            entity.Property(e => e.NoCargaViral2)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("NoCargaViral_2");
            entity.Property(e => e.NoCargaViral3)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("NoCargaViral_3");
            entity.Property(e => e.NoCargaViral4)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("NoCargaViral_4");
            entity.Property(e => e.NoCargaViral5)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("NoCargaViral_5");
            entity.Property(e => e.NoCargaViral6)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("NoCargaViral_6");
            entity.Property(e => e.NoCargaViral7)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("NoCargaViral_7");
            entity.Property(e => e.NoCargaViral8)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("NoCargaViral_8");
            entity.Property(e => e.NoCargaViral9)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("NoCargaViral_9");
        });

        modelBuilder.Entity<ListaCd4Mangua>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ListaCD4_MANGUA");

            entity.Property(e => e.Cd41)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("CD4_1");
            entity.Property(e => e.Cd42)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("CD4_2");
            entity.Property(e => e.Cd43)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("CD4_3");
            entity.Property(e => e.Cd44)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("CD4_4");
            entity.Property(e => e.IdListaCd4)
                .ValueGeneratedOnAdd()
                .HasColumnName("Id_ListaCD4");
        });

        modelBuilder.Entity<ListaRebotesVirale>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.CvAnterior).HasColumnName("CV_Anterior");
            entity.Property(e => e.CvEvaluada).HasColumnName("CV_Evaluada");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.IdPaciente).HasColumnName("Id_Paciente");
            entity.Property(e => e.ParRebote)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TipoIncremento)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MComunidadLinguistica>(entity =>
        {
            entity.HasKey(e => e.IdComunidadLinguistica)
                .HasName("aaaaaM_COMUNIDAD_LINGUISTICA")
                .IsClustered(false);

            entity.ToTable("M_COMUNIDAD_LINGUISTICA", tb => tb.HasComment("Comunidad lingüística"));

            entity.Property(e => e.IdComunidadLinguistica)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla");
            entity.Property(e => e.NomComunidadLinguistica)
                .HasMaxLength(50)
                .HasComment("Nombre de comunidad lingüística");
        });

        modelBuilder.Entity<MDepartamento>(entity =>
        {
            entity.HasKey(e => e.IdDepartamento)
                .HasName("aaaaaM_DEPARTAMENTO_PK")
                .IsClustered(false);

            entity.ToTable("M_DEPARTAMENTO", tb => tb.HasComment("Mantenimiento departamentos "));

            entity.Property(e => e.IdDepartamento).ValueGeneratedNever();
            entity.Property(e => e.NomDepartamento).HasMaxLength(50);
        });

        modelBuilder.Entity<MDiscapacidad>(entity =>
        {
            entity.HasKey(e => e.IdDiscapacidad)
                .HasName("aaaaaM_DISCAPACIDAD")
                .IsClustered(false);

            entity.ToTable("M_DISCAPACIDAD", tb => tb.HasComment("Discapacidad"));

            entity.Property(e => e.IdDiscapacidad)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla");
            entity.Property(e => e.NomDiscapacidad)
                .HasMaxLength(50)
                .HasComment("Nombre de discapacidad");
        });

        modelBuilder.Entity<MEnfermedadCim10>(entity =>
        {
            entity.HasKey(e => e.IdEnfermedadCim10)
                .HasName("aaaaaM_ENFERMEDAD_CIM10_PK")
                .IsClustered(false);

            entity.ToTable("M_ENFERMEDAD_CIM10", tb => tb.HasComment("Mantenimiento Enfermedades"));

            entity.Property(e => e.IdEnfermedadCim10)
                .HasMaxLength(20)
                .HasColumnName("IdEnfermedadCIM10");
            entity.Property(e => e.NomEnfermedadCim10)
                .HasMaxLength(255)
                .HasColumnName("NomEnfermedadCIM10");
        });

        modelBuilder.Entity<MEnfermedadDefinitorium>(entity =>
        {
            entity.HasKey(e => e.IdEnfermedadDefinitoria)
                .HasName("aaaaaM_ENFERMEDAD_DEFINITORIA_PK")
                .IsClustered(false);

            entity.ToTable("M_ENFERMEDAD_DEFINITORIA", tb => tb.HasComment("Mantenimiento Enfermedades Definitorias"));

            entity.Property(e => e.IdEnfermedadDefinitoria).HasMaxLength(20);
            entity.Property(e => e.NomEnfermedadDefinitoria).HasMaxLength(255);
        });

        modelBuilder.Entity<MEnfermedadRelacionadum>(entity =>
        {
            entity.HasKey(e => e.IdEnfermedadRelacionada)
                .HasName("aaaaaM_ENFERMEDAD_RELACIONADA_PK")
                .IsClustered(false);

            entity.ToTable("M_ENFERMEDAD_RELACIONADA", tb => tb.HasComment("Mantenimiento Enfermedades Relacionadas"));

            entity.Property(e => e.IdEnfermedadRelacionada).HasMaxLength(20);
            entity.Property(e => e.NomEnfermedadRelacionada).HasMaxLength(255);
        });

        modelBuilder.Entity<MHospital>(entity =>
        {
            entity.HasKey(e => e.IdHospital)
                .HasName("aaaaaM_HOSPITAL_PK")
                .IsClustered(false);

            entity.ToTable("M_HOSPITAL", tb => tb.HasComment("Mantenimiento Hospitales"));

            entity.Property(e => e.IdHospital).ValueGeneratedNever();
            entity.Property(e => e.Localizacion).HasMaxLength(100);
            entity.Property(e => e.NomHospital).HasMaxLength(100);
        });

        modelBuilder.Entity<MMetodoPlanificacion>(entity =>
        {
            entity.HasKey(e => e.IdMetodoPlanificacion);

            entity.ToTable("M_METODO_PLANIFICACION", tb => tb.HasComment("Metodo de planificación familiar"));

            entity.Property(e => e.IdMetodoPlanificacion)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla");
            entity.Property(e => e.NomMetodoPlanificacion)
                .HasMaxLength(50)
                .HasComment("Nombre del metodo de planificación familiar");
        });

        modelBuilder.Entity<MMotivosIngreso>(entity =>
        {
            entity.HasKey(e => e.IdMotivo)
                .HasName("aaaaaM_MOTIVOS_INGRESO_PK")
                .IsClustered(false);

            entity.ToTable("M_MOTIVOS_INGRESO", tb => tb.HasComment("Mantenimiento Ingresos Otros Motivos"));

            entity.Property(e => e.IdMotivo).HasMaxLength(20);
            entity.Property(e => e.NomMotivo).HasMaxLength(255);
        });

        modelBuilder.Entity<MMunicipio>(entity =>
        {
            entity.HasKey(e => e.IdMunicipio)
                .HasName("aaaaaM_MUNICIPIO_PK")
                .IsClustered(false);

            entity.ToTable("M_MUNICIPIO", tb => tb.HasComment("Mantenimiento Municipios"));

            entity.HasIndex(e => e.Departamento, "DEPARTAMENTOMUNICIPIO");

            entity.Property(e => e.IdMunicipio).ValueGeneratedNever();
            entity.Property(e => e.NomMunicipio).HasMaxLength(50);

            entity.HasOne(d => d.DepartamentoNavigation).WithMany(p => p.MMunicipios)
                .HasForeignKey(d => d.Departamento)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("M_MUNICIPIO_FK00");
        });

        modelBuilder.Entity<MNanr>(entity =>
        {
            entity.HasKey(e => e.IdNanr)
                .HasName("aaaaaM_NANR_PK")
                .IsClustered(false);

            entity.ToTable("M_NANR", tb => tb.HasComment("Mantenimiento valores N, A, NR"));

            entity.Property(e => e.IdNanr)
                .ValueGeneratedNever()
                .HasColumnName("IdNANR");
            entity.Property(e => e.NomNanr)
                .HasMaxLength(50)
                .HasColumnName("NomNANR");
        });

        modelBuilder.Entity<MPositivoNegativo>(entity =>
        {
            entity.HasKey(e => e.IdPositivoNegativo)
                .HasName("aaaaaM_POSITIVO_NEGATIVO_PK")
                .IsClustered(false);

            entity.ToTable("M_POSITIVO_NEGATIVO", tb => tb.HasComment("Mantenimiento Positivo, Negativo, NR\r\n"));

            entity.Property(e => e.IdPositivoNegativo).ValueGeneratedNever();
            entity.Property(e => e.NomPositivoNegativo).HasMaxLength(50);
        });

        modelBuilder.Entity<MPositivoNegativoDesc>(entity =>
        {
            entity.HasKey(e => e.IdPositivoNegativoDesc)
                .HasName("aaaaaM_POSITIVO_NEGATIVO_DESC_PK")
                .IsClustered(false);

            entity.ToTable("M_POSITIVO_NEGATIVO_DESC", tb => tb.HasComment("Mantenimiento Positivo, Negativo, Desconocido (utilizado en estado sero de la pareja)"));

            entity.Property(e => e.IdPositivoNegativoDesc).ValueGeneratedNever();
            entity.Property(e => e.NomPositivoNegativoDesc).HasMaxLength(50);
        });

        modelBuilder.Entity<MPositivoNegativoGri>(entity =>
        {
            entity.HasKey(e => e.IdPositivoNegativoGris)
                .HasName("aaaaaM_POSITIVO_NEGATIVO_GRIS_PK")
                .IsClustered(false);

            entity.ToTable("M_POSITIVO_NEGATIVO_GRIS", tb => tb.HasComment("Mantenimiento Positivo, Negativo, No específico (se usa en algunas hepatitis)\r\n"));

            entity.Property(e => e.IdPositivoNegativoGris).ValueGeneratedNever();
            entity.Property(e => e.NomPositivoNegativoGris).HasMaxLength(50);
        });

        modelBuilder.Entity<MPositivoNegativoMissing>(entity =>
        {
            entity.HasKey(e => e.IdPositivoNegativoMissing)
                .HasName("aaaaaM_POSITIVO_NEGATIVO_MISSING_PK")
                .IsClustered(false);

            entity.ToTable("M_POSITIVO_NEGATIVO_MISSING", tb => tb.HasComment("Mantenimiento Positivo, Negativo, Missing"));

            entity.Property(e => e.IdPositivoNegativoMissing).ValueGeneratedNever();
            entity.Property(e => e.NomPositivoNegativoMissing).HasMaxLength(50);
        });

        modelBuilder.Entity<MPositivoNegativoNoespecifico>(entity =>
        {
            entity.HasKey(e => e.IdPositivoNegativoNoEspecifico)
                .HasName("aaaaaM_POSITIVO_NEGATIVO_NOESPECIFICO_PK")
                .IsClustered(false);

            entity.ToTable("M_POSITIVO_NEGATIVO_NOESPECIFICO", tb => tb.HasComment("Mantenimiento Positivo, Negativo, No específico (se usa en hepatitis)\r\n"));

            entity.Property(e => e.IdPositivoNegativoNoEspecifico).ValueGeneratedNever();
            entity.Property(e => e.NomPositivoNegativoNoEspecifico).HasMaxLength(50);
        });

        modelBuilder.Entity<MPpd>(entity =>
        {
            entity.HasKey(e => e.IdPpd)
                .HasName("aaaaaM_PPD_PK")
                .IsClustered(false);

            entity.ToTable("M_PPD", tb => tb.HasComment("Mantenimiento Positivo (>=5), Negativo (<5)"));

            entity.Property(e => e.IdPpd)
                .ValueGeneratedNever()
                .HasColumnName("IdPPD");
            entity.Property(e => e.NomPpd)
                .HasMaxLength(50)
                .HasColumnName("NomPPD");
        });

        modelBuilder.Entity<MSiempreNunca>(entity =>
        {
            entity.HasKey(e => e.IdSiempreNunca)
                .HasName("aaaaaM_SIEMPRE_NUNCA_PK")
                .IsClustered(false);

            entity.ToTable("M_SIEMPRE_NUNCA", tb => tb.HasComment("Mantenimiento Siempre/Nunca"));

            entity.Property(e => e.IdSiempreNunca)
                .ValueGeneratedNever()
                .HasColumnName("IdSiempre_Nunca");
            entity.Property(e => e.NomSiempreNunca)
                .HasMaxLength(50)
                .HasColumnName("NomSiempre_Nunca");
        });

        modelBuilder.Entity<MSino>(entity =>
        {
            entity.HasKey(e => e.IdSiNo)
                .HasName("aaaaaM_SINO_PK")
                .IsClustered(false);

            entity.ToTable("M_SINO", tb => tb.HasComment("Si = 1/No = 2)"));

            entity.Property(e => e.IdSiNo).ValueGeneratedNever();
            entity.Property(e => e.NomSiNo).HasMaxLength(50);
        });

        modelBuilder.Entity<MSinonc>(entity =>
        {
            entity.HasKey(e => e.IdSiNoNc)
                .HasName("aaaaaM_SINONC_PK")
                .IsClustered(false);

            entity.ToTable("M_SINONC", tb => tb.HasComment("Mantenimiento valores Sí, No, NS/NC"));

            entity.Property(e => e.IdSiNoNc)
                .ValueGeneratedNever()
                .HasColumnName("Id_SiNoNC");
            entity.Property(e => e.NomSiNoNc)
                .HasMaxLength(50)
                .HasColumnName("NomSiNoNC");
        });

        modelBuilder.Entity<Observacione>(entity =>
        {
            entity.HasKey(e => e.IdObservaciones)
                .HasName("aaaaaOBSERVACIONES_PK")
                .IsClustered(false);

            entity.ToTable("OBSERVACIONES", tb => tb.HasComment("Datos Observaciones generales (del paciente)"));

            entity.HasIndex(e => e.IdPaciente, "PAC_IDOBSERVACIONES");

            entity.Property(e => e.IdObservaciones).ValueGeneratedNever();
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaObservaciones).HasColumnType("datetime");
            entity.Property(e => e.Observaciones).HasColumnType("ntext");
            entity.Property(e => e.Persona).HasMaxLength(50);

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.Observaciones)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("OBSERVACIONES_FK00");
        });

        modelBuilder.Entity<PacBaja>(entity =>
        {
            entity.HasKey(e => e.IdBaja)
                .HasName("aaaaaPAC_BAJA_PK")
                .IsClustered(false);

            entity.ToTable("PAC_BAJA", tb => tb.HasComment("Datos Baja del paciente"));

            entity.HasIndex(e => e.MotivoBaja, "MOTIVOBAJABAJA");

            entity.HasIndex(e => e.MotivoRelacionadoVih, "M_SINONCPAC_BAJA");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDPAC_BAJA");

            entity.Property(e => e.IdBaja).ValueGeneratedNever();
            entity.Property(e => e.Comentarios).HasColumnType("ntext");
            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaReactivacion)
                .HasComment("La fecha 01/01/1700 se utiliza como fecha nula")
                .HasColumnType("datetime");
            entity.Property(e => e.MotivoMuerte).HasMaxLength(20);
            entity.Property(e => e.MotivoRelacionadoVih).HasColumnName("MotivoRelacionadoVIH");
            entity.Property(e => e.TrasladoA).HasComment("Paciente traslado a otro UAI [M_HOSPITAL]");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.PacBajas)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("PAC_BAJA_FK02");

            entity.HasOne(d => d.MotivoBajaNavigation).WithMany(p => p.PacBajas)
                .HasForeignKey(d => d.MotivoBaja)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("PAC_BAJA_FK01");

            entity.HasOne(d => d.MotivoRelacionadoVihNavigation).WithMany(p => p.PacBajas)
                .HasForeignKey(d => d.MotivoRelacionadoVih)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("PAC_BAJA_FK00");

            entity.HasOne(d => d.TrasladoANavigation).WithMany(p => p.PacBajas)
                .HasForeignKey(d => d.TrasladoA)
                .HasConstraintName("PAC_BAJA_FK_TR");
        });

        modelBuilder.Entity<PacBajaEnfContribuyente>(entity =>
        {
            entity.HasKey(e => e.IdEnfContribuyente)
                .HasName("aaaaaPAC_BAJA_ENF_CONTRIBUYENTE_PK")
                .IsClustered(false);

            entity.ToTable("PAC_BAJA_ENF_CONTRIBUYENTE", tb => tb.HasComment("Datos Enfermedades Contribuyentes a la Muerte"));

            entity.HasIndex(e => e.NomEnfContribuyente, "M_ENFERMEDAD_CIM10ENF_CONTRIBUYENTE");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDENF_CONTRIBUYENTE");

            entity.Property(e => e.IdEnfContribuyente).ValueGeneratedNever();
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.NomEnfContribuyente).HasMaxLength(20);

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.PacBajaEnfContribuyentes)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("PAC_BAJA_ENF_CONTRIBUYENT_FK01");

            entity.HasOne(d => d.NomEnfContribuyenteNavigation).WithMany(p => p.PacBajaEnfContribuyentes)
                .HasForeignKey(d => d.NomEnfContribuyente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("PAC_BAJA_ENF_CONTRIBUYENT_FK00");
        });

        modelBuilder.Entity<PacBasale>(entity =>
        {
            entity.HasKey(e => e.IdPaciente)
                .HasName("aaaaaPAC_BASALES_PK")
                .IsClustered(false);

            entity.ToTable("PAC_BASALES", tb => tb.HasComment("Datos basales del paciente"));

            entity.HasIndex(e => e.IdGenero, "PAC_BASALESIdGenero");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDPAC_BASALES").IsUnique();

            entity.Property(e => e.IdPaciente).ValueGeneratedNever();
            entity.Property(e => e.Cedula).HasMaxLength(50);
            entity.Property(e => e.ColorMedicoCss)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ColorMedicoCSS");
            entity.Property(e => e.ComunidadLinguistica).HasComment("Comunidad lingüística");
            entity.Property(e => e.Direccion).HasMaxLength(250);
            entity.Property(e => e.EstadoSerologicoIngreso).HasComment("Estado serologico en momento de ingreso en cohorte [PAC_M_ESTADO_SEROLOGICO]");
            entity.Property(e => e.FactorRh)
                .HasComment("nou Nov08")
                .HasColumnName("FactorRH");
            entity.Property(e => e.Fecha1Visita).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaNacimiento).HasColumnType("datetime");
            entity.Property(e => e.FechaPositivoConfirmado)
                .HasComment("Fecha de confirmacion. En caso no infectado an ingreso.")
                .HasColumnType("datetime");
            entity.Property(e => e.GrupoSanguineo).HasComment("nou Nov08");
            entity.Property(e => e.Medico)
                .HasMaxLength(50)
                .HasComment("Setembre2008, es canvia de combo a text.");
            entity.Property(e => e.NumConsejeria)
                .HasMaxLength(50)
                .HasComment("nou Nov08");
            entity.Property(e => e.NumHospitalaria)
                .HasMaxLength(50)
                .HasComment("nou Nov08");
            entity.Property(e => e.NumeroIgss)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("№ de Afiliación IGSS")
                .HasColumnName("NumeroIGSS");
            entity.Property(e => e.PositivoConfirmado).HasComment("0 - no /1 - confirmado");
            entity.Property(e => e.PrimerApellido).HasMaxLength(50);
            entity.Property(e => e.PrimerNombre).HasMaxLength(50);
            entity.Property(e => e.Salario).HasMaxLength(50);
            entity.Property(e => e.SegundoApellido).HasMaxLength(50);
            entity.Property(e => e.SegundoNombre).HasMaxLength(50);
            entity.Property(e => e.TelefonoFijo).HasMaxLength(50);
            entity.Property(e => e.TelefonoMovil).HasMaxLength(50);
            entity.Property(e => e.TrasladoDe).HasComment("Paciente traslado de otro UAI [M_HOSPITAL]");
            entity.Property(e => e.TrasladoNhc)
                .HasMaxLength(50)
                .HasComment("Numero de historia cliínica en UAI previo")
                .HasColumnName("TrasladoNHC");

            entity.HasOne(d => d.ComunidadLinguisticaNavigation).WithMany(p => p.PacBasales)
                .HasForeignKey(d => d.ComunidadLinguistica)
                .HasConstraintName("PAC_BASALES_FK_ComLing");

            entity.HasOne(d => d.DepartamentoNacimientoNavigation).WithMany(p => p.PacBasaleDepartamentoNacimientoNavigations)
                .HasForeignKey(d => d.DepartamentoNacimiento)
                .HasConstraintName("PAC_BASALES_FK00");

            entity.HasOne(d => d.DepartamentoResidenciaNavigation).WithMany(p => p.PacBasaleDepartamentoResidenciaNavigations)
                .HasForeignKey(d => d.DepartamentoResidencia)
                .HasConstraintName("PAC_BASALES_FK01");

            entity.HasOne(d => d.EstadoCivilNavigation).WithMany(p => p.PacBasales)
                .HasForeignKey(d => d.EstadoCivil)
                .HasConstraintName("PAC_BASALES_FK06");

            entity.HasOne(d => d.EtniaNavigation).WithMany(p => p.PacBasales)
                .HasForeignKey(d => d.Etnia)
                .HasConstraintName("PAC_BASALES_FK07");

            entity.HasOne(d => d.FactorRhNavigation).WithMany(p => p.PacBasales)
                .HasForeignKey(d => d.FactorRh)
                .HasConstraintName("PAC_BASALES_FK04");

            entity.HasOne(d => d.GrupoSanguineoNavigation).WithMany(p => p.PacBasales)
                .HasForeignKey(d => d.GrupoSanguineo)
                .HasConstraintName("PAC_BASALES_FK09");

            entity.HasOne(d => d.IdGeneroNavigation).WithMany(p => p.PacBasales)
                .HasForeignKey(d => d.IdGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PAC_BASALES_FK08");

            entity.HasOne(d => d.IdPacienteNavigation).WithOne(p => p.PacBasale)
                .HasForeignKey<PacBasale>(d => d.IdPaciente)
                .HasConstraintName("PAC_BASALES_FK05");

            entity.HasOne(d => d.MunicipioNacimientoNavigation).WithMany(p => p.PacBasaleMunicipioNacimientoNavigations)
                .HasForeignKey(d => d.MunicipioNacimiento)
                .HasConstraintName("PAC_BASALES_FK02");

            entity.HasOne(d => d.MunicipioResidenciaNavigation).WithMany(p => p.PacBasaleMunicipioResidenciaNavigations)
                .HasForeignKey(d => d.MunicipioResidencia)
                .HasConstraintName("PAC_BASALES_FK03");

            entity.HasOne(d => d.NivelEducativoNavigation).WithMany(p => p.PacBasales)
                .HasForeignKey(d => d.NivelEducativo)
                .HasConstraintName("PAC_BASALES_FK10");

            entity.HasOne(d => d.PaisNacimientoNavigation).WithMany(p => p.PacBasalePaisNacimientoNavigations)
                .HasForeignKey(d => d.PaisNacimiento)
                .HasConstraintName("PAC_BASALES_FK11");

            entity.HasOne(d => d.PaisResidenciaNavigation).WithMany(p => p.PacBasalePaisResidenciaNavigations)
                .HasForeignKey(d => d.PaisResidencia)
                .HasConstraintName("PAC_BASALES_FK12");

            entity.HasOne(d => d.ReligionNavigation).WithMany(p => p.PacBasales)
                .HasForeignKey(d => d.Religion)
                .HasConstraintName("PAC_BASALES_FK13");

            entity.HasOne(d => d.SituacionLaboralNavigation).WithMany(p => p.PacBasales)
                .HasForeignKey(d => d.SituacionLaboral)
                .HasConstraintName("PAC_BASALES_FK14");

            entity.HasOne(d => d.TrasladoDeNavigation).WithMany(p => p.PacBasales)
                .HasForeignKey(d => d.TrasladoDe)
                .HasConstraintName("PAC_BASALES_FK_TR");
        });

        modelBuilder.Entity<PacBasalesTmp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_BASALES_tmp");

            entity.Property(e => e.Cedula).HasMaxLength(50);
            entity.Property(e => e.Direccion).HasMaxLength(250);
            entity.Property(e => e.FactorRh).HasColumnName("FactorRH");
            entity.Property(e => e.Fecha1Visita).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaNacimiento).HasColumnType("datetime");
            entity.Property(e => e.FechaPositivoConfirmado).HasColumnType("datetime");
            entity.Property(e => e.Medico).HasMaxLength(50);
            entity.Property(e => e.NumConsejeria).HasMaxLength(50);
            entity.Property(e => e.NumHospitalaria).HasMaxLength(50);
            entity.Property(e => e.NumeroIgss)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NumeroIGSS");
            entity.Property(e => e.PrimerApellido).HasMaxLength(50);
            entity.Property(e => e.PrimerNombre).HasMaxLength(50);
            entity.Property(e => e.Salario).HasMaxLength(50);
            entity.Property(e => e.SegundoApellido).HasMaxLength(50);
            entity.Property(e => e.SegundoNombre).HasMaxLength(50);
            entity.Property(e => e.TelefonoFijo).HasMaxLength(50);
            entity.Property(e => e.TelefonoMovil).HasMaxLength(50);
            entity.Property(e => e.TrasladoNhc)
                .HasMaxLength(50)
                .HasColumnName("TrasladoNHC");
        });

        modelBuilder.Entity<PacConductariesgo>(entity =>
        {
            entity.HasKey(e => e.IdConducta)
                .HasName("aaaaaPAC_CONDUCTARIESGO_PK")
                .IsClustered(false);

            entity.ToTable("PAC_CONDUCTARIESGO", tb => tb.HasComment("Datos Conducta de Riesgo del paciente"));

            entity.HasIndex(e => e.Udvp, "M_SINONCPAC_CONDUCTARIESGO");

            entity.HasIndex(e => e.ComparteJeringas, "M_SINONCPAC_CONDUCTARIESGO1");

            entity.HasIndex(e => e.Tabaco, "M_SINONCPAC_CONDUCTARIESGO2");

            entity.HasIndex(e => e.Udvpprevio, "M_SINONCPAC_CONDUCTARIESGO3");

            entity.HasIndex(e => e.Prision, "M_SINONCPAC_CONDUCTARIESGO4");

            entity.HasIndex(e => e.PrivadoLibertad, "M_SINONCPAC_CONDUCTARIESGO5");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDPAC_CONDUCTARIESGO");

            entity.HasIndex(e => e.GrupoVulnerabilidad, "PAC_M_GRUPOVULNERABILIDADPAC_CONDUCTARIESGO");

            entity.Property(e => e.IdConducta).ValueGeneratedNever();
            entity.Property(e => e.ConsumoAlcohol)
                .HasMaxLength(50)
                .HasComment("Abans era un num");
            entity.Property(e => e.FechaConductaRiesgo).HasColumnType("datetime");
            entity.Property(e => e.FechaEntrada).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaSalida).HasColumnType("datetime");
            entity.Property(e => e.FechaUltimaCompartida).HasColumnType("datetime");
            entity.Property(e => e.GrupoVulnerabilidad).HasComment("Nou camp relacionat amb PAC_M_GRUPOVULNERABILIDAD Set08");
            entity.Property(e => e.Udvp).HasColumnName("UDVP");
            entity.Property(e => e.Udvpprevio)
                .HasComment("Nou camp set08")
                .HasColumnName("UDVPPrevio");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.PacConductariesgos)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("PAC_CONDUCTARIESGO_FK01");
        });

        modelBuilder.Entity<PacDroga>(entity =>
        {
            entity.HasKey(e => e.IdDrogaPaciente)
                .HasName("aaaaaPAC_DROGA_PK")
                .IsClustered(false);

            entity.ToTable("PAC_DROGA", tb => tb.HasComment("Datos uso de drogas"));

            entity.HasIndex(e => e.IdConducta, "PAC_CONDUCTARIESGOPAC_DROGA");

            entity.HasIndex(e => e.IdDroga, "PAC_M_DROGAPAC_DROGA");

            entity.Property(e => e.IdDrogaPaciente).ValueGeneratedNever();
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdConductaNavigation).WithMany(p => p.PacDrogas)
                .HasForeignKey(d => d.IdConducta)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("PAC_DROGA_FK00");

            entity.HasOne(d => d.IdDrogaNavigation).WithMany(p => p.PacDrogas)
                .HasForeignKey(d => d.IdDroga)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("PAC_DROGA_FK01");
        });

        modelBuilder.Entity<PacId>(entity =>
        {
            entity.HasKey(e => e.IdPaciente)
                .HasName("aaaaaPAC_ID_PK")
                .IsClustered(false);

            entity.ToTable("PAC_ID", tb => tb.HasComment("Tabla madre de IDs"));

            entity.HasIndex(e => e.Procedencia, "PAC_M_PROCEDENCIAPAC_ID");

            entity.Property(e => e.IdPaciente)
                .ValueGeneratedNever()
                .HasComment("ID Secuencial por código");
            entity.Property(e => e.Baja).HasComment("Nos dice si el paciente es baja o no");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.IdMangua)
                .HasMaxLength(50)
                .HasComment("SDDMMAAPDDMMXXYYNN");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasComment("Num de Historia Clinica del paciente")
                .HasColumnName("NHC");
            entity.Property(e => e.Procedencia).HasComment("Hospital del que procede el Paciente");
            entity.Property(e => e.YDbId)
                .HasComment("Procedencia de base de datos (Sólo la base de datos combinada)")
                .HasColumnName("Y_DB_ID");

            entity.HasOne(d => d.ProcedenciaNavigation).WithMany(p => p.PacIds)
                .HasForeignKey(d => d.Procedencia)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("PAC_ID_FK00");
        });

        modelBuilder.Entity<PacIdT>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PAC_ID_T");

            entity.Property(e => e.Nhc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<PacInterconsultaMTipo>(entity =>
        {
            entity.HasKey(e => e.IdInterconsultaTipo)
                .HasName("aaaaaPAC_INTERCONSULTA_M_TIPO")
                .IsClustered(false);

            entity.ToTable("PAC_INTERCONSULTA_M_TIPO", tb => tb.HasComment("Tipo de interconsulta"));

            entity.Property(e => e.IdInterconsultaTipo)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla")
                .HasColumnName("idInterconsultaTipo");
            entity.Property(e => e.NomInterconsultaTipo)
                .HasMaxLength(50)
                .HasComment("Nombre tipo de interconsulta");
        });

        modelBuilder.Entity<PacInterconsultum>(entity =>
        {
            entity.HasKey(e => e.IdInterconsulta)
                .HasName("aaaaaPAC_INTERCONSULTA_PK")
                .IsClustered(false);

            entity.ToTable("PAC_INTERCONSULTA", tb => tb.HasComment("Interconsultas"));

            entity.Property(e => e.IdInterconsulta)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla");
            entity.Property(e => e.Comentario).HasComment("Comentario");
            entity.Property(e => e.FechaInterconsulta)
                .HasComment("Fecha de interconsulta")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion)
                .HasComment("Fecha y tiempo de modificación")
                .HasColumnType("datetime");
            entity.Property(e => e.IdPaciente).HasComment("Identificador del paciente");
            entity.Property(e => e.InterconsultaTipo).HasComment("Tipo de interconsulta");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.PacInterconsulta)
                .HasForeignKey(d => d.IdPaciente)
                .HasConstraintName("PAC_INTERCONSULTA_FKPACID");

            entity.HasOne(d => d.InterconsultaInternaNavigation).WithMany(p => p.PacInterconsulta)
                .HasForeignKey(d => d.InterconsultaInterna)
                .HasConstraintName("PAC_INTERCONSULTA_FK02");

            entity.HasOne(d => d.InterconsultaTipoNavigation).WithMany(p => p.PacInterconsulta)
                .HasForeignKey(d => d.InterconsultaTipo)
                .HasConstraintName("PAC_INTERCONSULTA_FK01");
        });

        modelBuilder.Entity<PacMDroga>(entity =>
        {
            entity.HasKey(e => e.IdDroga)
                .HasName("aaaaaPAC_M_DROGA_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_DROGA", tb => tb.HasComment("Mantenimiento drogas"));

            entity.Property(e => e.IdDroga).ValueGeneratedNever();
            entity.Property(e => e.NomDroga).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMEstadoSerologico>(entity =>
        {
            entity.HasKey(e => e.IdEstadoSerologico)
                .HasName("aaaaaPAC_M_ESTADO_SEROLOGICO_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_ESTADO_SEROLOGICO", tb => tb.HasComment("Categorias para [PAC_BASALES].[EstadoSerologicoIngreso]"));

            entity.Property(e => e.IdEstadoSerologico).ValueGeneratedNever();
            entity.Property(e => e.NomEstadoSerologico).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMEstadocivil>(entity =>
        {
            entity.HasKey(e => e.IdEstadoCivil)
                .HasName("aaaaaPAC_M_ESTADOCIVIL_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_ESTADOCIVIL", tb => tb.HasComment("Mantenimiento Estado Civil"));

            entity.Property(e => e.IdEstadoCivil).ValueGeneratedNever();
            entity.Property(e => e.NomEstadoCivil).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMEtnium>(entity =>
        {
            entity.HasKey(e => e.IdEtnia)
                .HasName("aaaaaPAC_M_ETNIA_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_ETNIA", tb => tb.HasComment("Mantenimiento Etnias"));

            entity.Property(e => e.IdEtnia).ValueGeneratedNever();
            entity.Property(e => e.NomEtnia).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMGenero>(entity =>
        {
            entity.HasKey(e => e.IdGenero)
                .HasName("aaaaaPAC_M_GENERO_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_GENERO", tb => tb.HasComment("Mantenimiento Género (hombre, mujer)"));

            entity.Property(e => e.IdGenero).ValueGeneratedNever();
            entity.Property(e => e.NomGenero).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMGruposanguineo>(entity =>
        {
            entity.HasKey(e => e.IdGrupoSanguineo)
                .HasName("aaaaaPAC_M_GRUPOSANGUINEO_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_GRUPOSANGUINEO", tb => tb.HasComment("Mantenimiento Grupo Sanguíneo"));

            entity.Property(e => e.IdGrupoSanguineo).ValueGeneratedNever();
            entity.Property(e => e.NomGrupoSanguineo).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMGrupotransmision>(entity =>
        {
            entity.HasKey(e => e.IdGrupoTransmision)
                .HasName("aaaaaPAC_M_GRUPOTRANSMISION_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_GRUPOTRANSMISION", tb => tb.HasComment("Mantenimiento Grupos de Transmisión"));

            entity.Property(e => e.IdGrupoTransmision).ValueGeneratedNever();
            entity.Property(e => e.NomGrupoTransmision).HasMaxLength(100);
        });

        modelBuilder.Entity<PacMGrupovulnerabilidad>(entity =>
        {
            entity.HasKey(e => e.IdGrupoVulnerabilidad)
                .HasName("aaaaaPAC_M_GRUPOVULNERABILIDAD_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_GRUPOVULNERABILIDAD", tb => tb.HasComment("Mantenimiento Grupo Vulnerabilidad"));

            entity.Property(e => e.IdGrupoVulnerabilidad).ValueGeneratedNever();
            entity.Property(e => e.NomGrupoVulnerabilidad).HasMaxLength(100);
        });

        modelBuilder.Entity<PacMKarnofsky>(entity =>
        {
            entity.HasKey(e => e.IdKarnofsky)
                .HasName("aaaaaPAC_M_KARNOFSKY_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_KARNOFSKY", tb => tb.HasComment("Mantenimiento valors Karnofsky"));

            entity.Property(e => e.IdKarnofsky).ValueGeneratedNever();
            entity.Property(e => e.Contenido).HasMaxLength(100);
            entity.Property(e => e.NomKarnofsky).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMMotivobaja>(entity =>
        {
            entity.HasKey(e => e.IdMotivoBaja)
                .HasName("aaaaaPAC_M_MOTIVOBAJA_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_MOTIVOBAJA", tb => tb.HasComment("Mantenimiento motivos de baja"));

            entity.Property(e => e.IdMotivoBaja).ValueGeneratedNever();
            entity.Property(e => e.NomMotivoBaja).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMNiveleducativo>(entity =>
        {
            entity.HasKey(e => e.IdNivelEducativo)
                .HasName("aaaaaPAC_M_NIVELEDUCATIVO_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_NIVELEDUCATIVO", tb => tb.HasComment("Mantenimiento niveles educativos"));

            entity.Property(e => e.IdNivelEducativo).ValueGeneratedNever();
            entity.Property(e => e.NomNivelEducativo).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMOrientacionsexual>(entity =>
        {
            entity.HasKey(e => e.IdOrientacionSexual)
                .HasName("aaaaaPAC_M_ORIENTACIONSEXUAL_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_ORIENTACIONSEXUAL", tb => tb.HasComment("Mantenimiento Orientacion sexual"));

            entity.Property(e => e.IdOrientacionSexual).ValueGeneratedNever();
            entity.Property(e => e.NomOrientacionSexual).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMPai>(entity =>
        {
            entity.HasKey(e => e.IdPais)
                .HasName("aaaaaPAC_M_PAIS_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_PAIS", tb => tb.HasComment("Mantenimiento paises"));

            entity.Property(e => e.IdPais).ValueGeneratedNever();
            entity.Property(e => e.NomPais).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMProcedencium>(entity =>
        {
            entity.HasKey(e => e.IdProcedencia)
                .HasName("aaaaaPAC_M_PROCEDENCIA_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_PROCEDENCIA", tb => tb.HasComment("Mantenimiento procedencia (hospitales donde estará mangua)"));

            entity.Property(e => e.IdProcedencia).ValueGeneratedNever();
            entity.Property(e => e.NomProcedencia).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMReligion>(entity =>
        {
            entity.HasKey(e => e.IdReligion)
                .HasName("aaaaaPAC_M_RELIGION_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_RELIGION", tb => tb.HasComment("Mantenimiento religiones"));

            entity.Property(e => e.IdReligion).ValueGeneratedNever();
            entity.Property(e => e.NomReligion).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMSituacionlaboral>(entity =>
        {
            entity.HasKey(e => e.IdSituacionLaboral)
                .HasName("aaaaaPAC_M_SITUACIONLABORAL_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_SITUACIONLABORAL", tb => tb.HasComment("Mantenimiento situaciones laborales"));

            entity.Property(e => e.IdSituacionLaboral).ValueGeneratedNever();
            entity.Property(e => e.NomSituacionLaboral).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMSituacionvihRazon>(entity =>
        {
            entity.HasKey(e => e.IdRazonTest)
                .HasName("aaaaaPAC_M_SITUACIONVIH_RAZON_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_SITUACIONVIH_RAZON", tb => tb.HasComment("Mantenimiento Motivo por el que se realiza el test de VIH"));

            entity.HasIndex(e => e.IdRazonTest, "IdRazonTest");

            entity.Property(e => e.IdRazonTest).ValueGeneratedNever();
            entity.Property(e => e.NomRazonTest).HasMaxLength(100);
        });

        modelBuilder.Entity<PacMSituacionvihTipocentro>(entity =>
        {
            entity.HasKey(e => e.IdTipoCentro)
                .HasName("aaaaaPAC_M_SITUACIONVIH_TIPOCENTRO_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_SITUACIONVIH_TIPOCENTRO", tb => tb.HasComment("Mantenimiento tipos de centros en los que se realiza la prueba VIH"));

            entity.HasIndex(e => e.IdTipoCentro, "IdRAzonPrueba");

            entity.Property(e => e.IdTipoCentro).ValueGeneratedNever();
            entity.Property(e => e.NomTipoCentro).HasMaxLength(50);
        });

        modelBuilder.Entity<PacMTipoparejasexual>(entity =>
        {
            entity.HasKey(e => e.IdTipoPareja)
                .HasName("aaaaaPAC_M_TIPOPAREJASEXUAL_PK")
                .IsClustered(false);

            entity.ToTable("PAC_M_TIPOPAREJASEXUAL", tb => tb.HasComment("Mantenimiento tipos de parejas sexuales"));

            entity.Property(e => e.IdTipoPareja).ValueGeneratedNever();
            entity.Property(e => e.NomTipoPareja).HasMaxLength(50);
        });

        modelBuilder.Entity<PacPersonacontacto>(entity =>
        {
            entity.HasKey(e => e.IdPaciente)
                .HasName("aaaaaPAC_PERSONACONTACTO_PK")
                .IsClustered(false);

            entity.ToTable("PAC_PERSONACONTACTO", tb => tb.HasComment("Datos de la persona de contacto del paciente"));

            entity.HasIndex(e => e.IdPaciente, "IdPaciente");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDPAC_PERSONACONTACTO").IsUnique();

            entity.Property(e => e.IdPaciente).ValueGeneratedNever();
            entity.Property(e => e.Domicilio).HasMaxLength(100);
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.NombreApellidos).HasMaxLength(50);
            entity.Property(e => e.OtrosContactos).HasMaxLength(255);
            entity.Property(e => e.Relacion).HasMaxLength(50);
            entity.Property(e => e.Telefono).HasMaxLength(50);

            entity.HasOne(d => d.IdPacienteNavigation).WithOne(p => p.PacPersonacontacto)
                .HasForeignKey<PacPersonacontacto>(d => d.IdPaciente)
                .HasConstraintName("PAC_PERSONACONTACTO_FK00");
        });

        modelBuilder.Entity<PacRelacion>(entity =>
        {
            entity.HasKey(e => e.IdRelacion);

            entity.ToTable("PAC_RELACION");

            entity.Property(e => e.IdRelacion).HasComment("Id de tabla PAC_RELACION");
            entity.Property(e => e.FechaModificacion)
                .HasComment("Fecha y tiempo de modificacion")
                .HasColumnType("datetime");
            entity.Property(e => e.IdPacienteA).HasComment("Identificador del paciente A");
            entity.Property(e => e.IdPacienteB).HasComment("Identificador del paciente B");
            entity.Property(e => e.TipoRelacion).HasComment("Tipo de relacion. Tabla PAC_RELACION_M");

            entity.HasOne(d => d.IdPacienteANavigation).WithMany(p => p.PacRelacionIdPacienteANavigations)
                .HasForeignKey(d => d.IdPacienteA)
                .HasConstraintName("FK_PAC_RELACION_PAC_ID_A");

            entity.HasOne(d => d.IdPacienteBNavigation).WithMany(p => p.PacRelacionIdPacienteBNavigations)
                .HasForeignKey(d => d.IdPacienteB)
                .HasConstraintName("FK_PAC_RELACION_PAC_ID_B");

            entity.HasOne(d => d.TipoRelacionNavigation).WithMany(p => p.PacRelacions)
                .HasForeignKey(d => d.TipoRelacion)
                .HasConstraintName("FK_PAC_RELACION_M_TIPO_PAC_RELACION");
        });

        modelBuilder.Entity<PacRelacionMTipo>(entity =>
        {
            entity.HasKey(e => e.IdTipoRelacion);

            entity.ToTable("PAC_RELACION_M_TIPO");

            entity.Property(e => e.IdTipoRelacion).ValueGeneratedNever();
            entity.Property(e => e.NomRelacionAb)
                .HasMaxLength(50)
                .HasColumnName("NomRelacionAB");
            entity.Property(e => e.NomRelacionBa)
                .HasMaxLength(50)
                .HasColumnName("NomRelacionBA");
        });

        modelBuilder.Entity<PacSituacionvih>(entity =>
        {
            entity.HasKey(e => e.IdPaciente)
                .HasName("aaaaaPAC_SITUACIONVIH_PK")
                .IsClustered(false);

            entity.ToTable("PAC_SITUACIONVIH", tb => tb.HasComment("Datos situación VIH del paciente"));

            entity.HasIndex(e => e.GrupoTransmision, "GRUPOTRANSMISIONSituacionVIH");

            entity.HasIndex(e => e.LugarOrientacion, "M_HOSPITALPAC_SITUACIONVIH");

            entity.HasIndex(e => e.LugarVih, "M_HOSPITALPAC_SITUACIONVIH1");

            entity.HasIndex(e => e.TratamientoArvprevio, "M_SINONCPAC_SITUACIONVIH");

            entity.HasIndex(e => e.ControlVihiniciadoAqui, "M_SINONCPAC_SITUACIONVIH1");

            entity.HasIndex(e => e.TestVihprevio, "M_SINONCPAC_SITUACIONVIH2");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDPAC_SITUACIONVIH").IsUnique();

            entity.HasIndex(e => e.TipoCentro, "PAC_M_SITUACIONVIH_TIPOCENTROPAC_SITUACIONVIH");

            entity.HasIndex(e => e.RazonTest, "PAC_SITUACIONVIH_RAZONPAC_SITUACIONVIH");

            entity.Property(e => e.IdPaciente).ValueGeneratedNever();
            entity.Property(e => e.ControlVihiniciadoAqui).HasColumnName("ControlVIHIniciadoAqui");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaOrientacion).HasColumnType("datetime");
            entity.Property(e => e.FechaSituacionVih)
                .HasColumnType("datetime")
                .HasColumnName("FechaSituacionVIH");
            entity.Property(e => e.FechaUltimoVihneg)
                .HasColumnType("datetime")
                .HasColumnName("FechaUltimoVIHNeg");
            entity.Property(e => e.FechaVih)
                .HasColumnType("datetime")
                .HasColumnName("FechaVIH");
            entity.Property(e => e.LugarVih).HasColumnName("LugarVIH");
            entity.Property(e => e.OtroTipoCentro)
                .HasMaxLength(50)
                .HasComment("nou");
            entity.Property(e => e.TestVihprevio).HasColumnName("TestVIHPrevio");
            entity.Property(e => e.TipoCentro).HasComment("nou");
            entity.Property(e => e.TratamientoArvprevio).HasColumnName("TratamientoARVPrevio");

            entity.HasOne(d => d.IdPacienteNavigation).WithOne(p => p.PacSituacionvih)
                .HasForeignKey<PacSituacionvih>(d => d.IdPaciente)
                .HasConstraintName("PAC_SITUACIONVIH_FK01");
        });

        modelBuilder.Entity<PacSociodemog>(entity =>
        {
            entity.HasKey(e => e.IdPacSociodemog)
                .HasName("aaaaaPAC_SOCIODEMOG_PK")
                .IsClustered(false);

            entity.ToTable("PAC_SOCIODEMOG", tb => tb.HasComment("Datos sociodemográficos"));

            entity.Property(e => e.IdPacSociodemog).ValueGeneratedNever();
            entity.Property(e => e.AgricolaMigrante).HasComment("Agricola migrante");
            entity.Property(e => e.AnosCompletos).HasComment("Años completos de educación");
            entity.Property(e => e.Discapacidad).HasComment("Discapacidad");
            entity.Property(e => e.EstadoCivil).HasComment("Estado civil");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaSociodemog).HasColumnType("datetime");
            entity.Property(e => e.Igss)
                .HasComment("Afiliado a IGSS")
                .HasColumnName("IGSS");
            entity.Property(e => e.NivelEducativo).HasComment("Nivel educativo");
            entity.Property(e => e.NumHijos).HasComment("Numero de hijos");
            entity.Property(e => e.Religion).HasComment("Religión");
            entity.Property(e => e.Salario)
                .HasMaxLength(50)
                .HasComment("Salario");
            entity.Property(e => e.SituacionLaboral).HasComment("Situación laboral");

            entity.HasOne(d => d.DiscapacidadNavigation).WithMany(p => p.PacSociodemogs)
                .HasForeignKey(d => d.Discapacidad)
                .HasConstraintName("PAC_SOCIODEMOG_FK16");

            entity.HasOne(d => d.EstadoCivilNavigation).WithMany(p => p.PacSociodemogs)
                .HasForeignKey(d => d.EstadoCivil)
                .HasConstraintName("PAC_SOCIODEMOG_FK06");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.PacSociodemogs)
                .HasForeignKey(d => d.IdPaciente)
                .HasConstraintName("PAC_SOCIODEMOG_FK05");

            entity.HasOne(d => d.IgssNavigation).WithMany(p => p.PacSociodemogs)
                .HasForeignKey(d => d.Igss)
                .HasConstraintName("PAC_SOCIODEMOG_FK17");

            entity.HasOne(d => d.NivelEducativoNavigation).WithMany(p => p.PacSociodemogs)
                .HasForeignKey(d => d.NivelEducativo)
                .HasConstraintName("PAC_SOCIODEMOG_FK10");

            entity.HasOne(d => d.ReligionNavigation).WithMany(p => p.PacSociodemogs)
                .HasForeignKey(d => d.Religion)
                .HasConstraintName("PAC_SOCIODEMOG_FK15");

            entity.HasOne(d => d.SituacionLaboralNavigation).WithMany(p => p.PacSociodemogs)
                .HasForeignKey(d => d.SituacionLaboral)
                .HasConstraintName("PAC_SOCIODEMOG_FK14");
        });

        modelBuilder.Entity<PacVidasexual>(entity =>
        {
            entity.HasKey(e => e.IdVidaSexual)
                .HasName("aaaaaPAC_VIDASEXUAL_PK")
                .IsClustered(false);

            entity.ToTable("PAC_VIDASEXUAL", tb => tb.HasComment("Datos vida sexual "));

            entity.HasIndex(e => e.UsoConsistentePreservativo, "M_SIEMPRE_NUNCAPAC_VIDASEXUAL");

            entity.HasIndex(e => e.RelacionesSexuales, "M_SINONCPAC_VIDASEXUAL");

            entity.HasIndex(e => e.RelacionesPenetracion, "M_SINONCPAC_VIDASEXUAL1");

            entity.HasIndex(e => e.ParejaControladaAqui, "M_SINONCPAC_VIDASEXUAL2");

            entity.HasIndex(e => e.IntercambioPorSexo, "M_SINONCPAC_VIDASEXUAL3");

            entity.HasIndex(e => e.UltimaRelacionEstablePreservativo, "M_SINONCPAC_VIDASEXUAL4");

            entity.HasIndex(e => e.UltimaRelacionOcasionalPreservativo, "M_SINONCPAC_VIDASEXUAL5");

            entity.HasIndex(e => e.AbusoSexual, "M_SINONCPAC_VIDASEXUAL6");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDPAC_VIDASEXUAL");

            entity.HasIndex(e => e.OrientacionSexual, "PAC_M_ORIENTACIONSEXUALPAC_VIDASEXUAL");

            entity.HasIndex(e => e.TipoParejasSexuales, "PAC_M_TIPOPAREJASEXUALPAC_VIDASEXUAL");

            entity.HasIndex(e => e.EstadoSeroParejaActual, "POSITIVO_NEGATIVO_DESCPAC_VIDASEXUAL");

            entity.Property(e => e.IdVidaSexual).ValueGeneratedNever();
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaVidaSexual).HasColumnType("datetime");
            entity.Property(e => e.UsoConsistentePreservativo).HasComment("Nou camp enllaçat amb M_SIEMPRE_NUNCA");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.PacVidasexuals)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("PAC_VIDASEXUAL_FK01");
        });

        modelBuilder.Entity<PacsEstudioCambiosEsquema>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PacsEstudioCambiosEsquema");

            entity.Property(e => e.AnalisisCambio1)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_1");
            entity.Property(e => e.AnalisisCambio2)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_2");
            entity.Property(e => e.AnalisisCambio3)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_3");
            entity.Property(e => e.AnalisisCambio4)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_4");
            entity.Property(e => e.AnalisisCambio5)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_5");
            entity.Property(e => e.AnalisisCambio6)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_6");
            entity.Property(e => e.AnalisisCambio7)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_7");
            entity.Property(e => e.AnalisisCambio8)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("AnalisisCambio_8");
            entity.Property(e => e.DetalleCambioEsquema1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_1");
            entity.Property(e => e.DetalleCambioEsquema2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_2");
            entity.Property(e => e.DetalleCambioEsquema3)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_3");
            entity.Property(e => e.DetalleCambioEsquema4)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_4");
            entity.Property(e => e.DetalleCambioEsquema5)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_5");
            entity.Property(e => e.DetalleCambioEsquema6)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_6");
            entity.Property(e => e.DetalleCambioEsquema7)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_7");
            entity.Property(e => e.DetalleCambioEsquema8)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DetalleCambioEsquema_8");
            entity.Property(e => e.EstatusCambio1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_1");
            entity.Property(e => e.EstatusCambio2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_2");
            entity.Property(e => e.EstatusCambio3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_3");
            entity.Property(e => e.EstatusCambio4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_4");
            entity.Property(e => e.EstatusCambio5)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_5");
            entity.Property(e => e.EstatusCambio6)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_6");
            entity.Property(e => e.EstatusCambio7)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_7");
            entity.Property(e => e.EstatusCambio8)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EstatusCambio_8");
            entity.Property(e => e.FechaCambio1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_1");
            entity.Property(e => e.FechaCambio2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_2");
            entity.Property(e => e.FechaCambio3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_3");
            entity.Property(e => e.FechaCambio4)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_4");
            entity.Property(e => e.FechaCambio5)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_5");
            entity.Property(e => e.FechaCambio6)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_6");
            entity.Property(e => e.FechaCambio7)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_7");
            entity.Property(e => e.FechaCambio8)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FechaCambio_8");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.Nhc)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<ParesRebotesVirale>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.AdherenciaMaxima).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.AdherenciaMinima).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.CvAnterior).HasColumnName("CV_Anterior");
            entity.Property(e => e.CvEvaluada).HasColumnName("CV_Evaluada");
            entity.Property(e => e.EvaluadoEnDias).HasColumnName("EvaluadoEn_Dias");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.IdPaciente).HasColumnName("Id_Paciente");
            entity.Property(e => e.Nhc)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("NHC");
            entity.Property(e => e.ParRebote)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PromAdherenciaEnPeriodo).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.PromAutoAdherenciaEnPeriodo).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.TipoIncremento)
                .HasMaxLength(25)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PediatricoBasale>(entity =>
        {
            entity.HasKey(e => e.IdPaciente)
                .HasName("aaaaaPEDI_PEDIATRICO_BASALES_PK")
                .IsClustered(false);

            entity.ToTable("PEDIATRICO_BASALES", tb => tb.HasComment("Datos basales adicionales para pacientes pediátricos"));

            entity.Property(e => e.IdPaciente)
                .ValueGeneratedNever()
                .HasComment("Identificador de paciente [PAC_ID]");
            entity.Property(e => e.Amniorrexis).HasComment("Amniorrexis [PEDIATRICO_M_AMNIORREXIS]");
            entity.Property(e => e.AnomaliasCongenitas).HasComment("Anomalias congenitas");
            entity.Property(e => e.Apgar).HasComment("Apgar (num)");
            entity.Property(e => e.Apgar5).HasComment("Apgar 5 minutos");
            entity.Property(e => e.AspectoLiquido).HasComment("Aspecto líquido amniótico [PEDIATRICO_M_ASPECTO_LIQUIDO]");
            entity.Property(e => e.EdadGestacional).HasComment("Edad gestacional");
            entity.Property(e => e.FechaLactanciaFin)
                .HasComment("Fecha fin de lactancia materna")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaLactanciaInicio)
                .HasComment("Fecha inicio de lactancia materna")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.LactanciaDias).HasComment("Lactancia antes de ingreso. Dias");
            entity.Property(e => e.LactanciaTipo).HasComment("Tipo de lactancia");
            entity.Property(e => e.NumOrdenNacimiento).HasComment("Num orden en nacimiento");
            entity.Property(e => e.Peso).HasComment("Peso en nacimiento");
            entity.Property(e => e.ProcInvasivos).HasComment("Procedimientos invasivos parto [PEDIATRICO_M_PROC_INVASIVOS]");
            entity.Property(e => e.ProfArv)
                .HasComment("Profilaxis antirretroviral intra parto [PEDIATRICO_M_PROF_ARV]")
                .HasColumnName("ProfARV");
            entity.Property(e => e.Riesgo).HasComment("Riesgo");
            entity.Property(e => e.SaturacionOxigeno).HasComment("Saturación oxigeno en el niño/a (0-100%)");
            entity.Property(e => e.SemanasEmbarazo).HasComment("Semanas de embarazo");
            entity.Property(e => e.Talla).HasComment("Talla en nacimiento");
            entity.Property(e => e.TamanoCrecimiento).HasComment("Tamano de crecimiento");
            entity.Property(e => e.TiempoBolsaRota).HasComment("Tiempo de bolsa rota (minutas)");
            entity.Property(e => e.TipoPresentacion).HasComment("Tipo de presentación [PEDIATRICO_M_TIPO_PRESENTACION]");
            entity.Property(e => e.ViaParto).HasComment("Vía de parto [PEDIATRICO_M_VIA_PARTO]");

            entity.HasOne(d => d.AmniorrexisNavigation).WithMany(p => p.PediatricoBasales)
                .HasForeignKey(d => d.Amniorrexis)
                .HasConstraintName("PEDIATRICO_BASALES_FK03");

            entity.HasOne(d => d.AspectoLiquidoNavigation).WithMany(p => p.PediatricoBasales)
                .HasForeignKey(d => d.AspectoLiquido)
                .HasConstraintName("PEDIATRICO_BASALES_FK06");

            entity.HasOne(d => d.IdPacienteNavigation).WithOne(p => p.PediatricoBasale)
                .HasForeignKey<PediatricoBasale>(d => d.IdPaciente)
                .HasConstraintName("PEDIATRICO_BASALES_FK00");

            entity.HasOne(d => d.ProcInvasivosNavigation).WithMany(p => p.PediatricoBasales)
                .HasForeignKey(d => d.ProcInvasivos)
                .HasConstraintName("PEDIATRICO_BASALES_FK04");

            entity.HasOne(d => d.ProfArvNavigation).WithMany(p => p.PediatricoBasales)
                .HasForeignKey(d => d.ProfArv)
                .HasConstraintName("PEDIATRICO_BASALES_FK05");

            entity.HasOne(d => d.TipoPresentacionNavigation).WithMany(p => p.PediatricoBasales)
                .HasForeignKey(d => d.TipoPresentacion)
                .HasConstraintName("PEDIATRICO_BASALES_FK02");

            entity.HasOne(d => d.ViaPartoNavigation).WithMany(p => p.PediatricoBasales)
                .HasForeignKey(d => d.ViaParto)
                .HasConstraintName("PEDIATRICO_BASALES_FK01");
        });

        modelBuilder.Entity<PediatricoMAmniorrexi>(entity =>
        {
            entity.HasKey(e => e.IdAmniorrexis)
                .HasName("aaaaaPEDIATRICO_M_AMNIORREXIS_PK")
                .IsClustered(false);

            entity.ToTable("PEDIATRICO_M_AMNIORREXIS", tb => tb.HasComment("Categorias para [PEDIATRICO_BASALES].[Amniorrexis]"));

            entity.Property(e => e.IdAmniorrexis).ValueGeneratedNever();
            entity.Property(e => e.NomAmniorrexis).HasMaxLength(50);
        });

        modelBuilder.Entity<PediatricoMAspectoLiquido>(entity =>
        {
            entity.HasKey(e => e.IdAspectoLiquido)
                .HasName("aaaaaPEDIATRICO_M_ASPECTO_LIQUIDO_PK")
                .IsClustered(false);

            entity.ToTable("PEDIATRICO_M_ASPECTO_LIQUIDO", tb => tb.HasComment("Categorias para [PEDIATRICO_BASALES].[AspectoLiquido]"));

            entity.Property(e => e.IdAspectoLiquido).ValueGeneratedNever();
            entity.Property(e => e.NomAspectoLiquido).HasMaxLength(50);
        });

        modelBuilder.Entity<PediatricoMGenero>(entity =>
        {
            entity.HasKey(e => e.IdGenero)
                .HasName("aaaaaPEDIATRICO_M_GENERO_PK")
                .IsClustered(false);

            entity.ToTable("PEDIATRICO_M_GENERO", tb => tb.HasComment("Genero de niño(a)"));

            entity.Property(e => e.IdGenero).ValueGeneratedNever();
            entity.Property(e => e.NomGenero).HasMaxLength(50);
        });

        modelBuilder.Entity<PediatricoMLactancium>(entity =>
        {
            entity.HasKey(e => e.IdLactancia)
                .HasName("aaaaaPEDIATRICO_M_LACTANCIA_PK")
                .IsClustered(false);

            entity.ToTable("PEDIATRICO_M_LACTANCIA", tb => tb.HasComment("Categorias para [SIGNOSVITALES].[Lactancia]"));

            entity.Property(e => e.IdLactancia).ValueGeneratedNever();
            entity.Property(e => e.NomLactancia).HasMaxLength(150);
        });

        modelBuilder.Entity<PediatricoMProcInvasivo>(entity =>
        {
            entity.HasKey(e => e.IdProcInvasivos)
                .HasName("aaaaaPEDIATRICO_M_PROC_INVASIVOS_PK")
                .IsClustered(false);

            entity.ToTable("PEDIATRICO_M_PROC_INVASIVOS", tb => tb.HasComment("Categorias para [PEDIATRICO_BASALES].[ProcInvasivos]"));

            entity.Property(e => e.IdProcInvasivos).ValueGeneratedNever();
            entity.Property(e => e.NomProcInvasivos).HasMaxLength(50);
        });

        modelBuilder.Entity<PediatricoMProfArv>(entity =>
        {
            entity.HasKey(e => e.IdProfArv)
                .HasName("aaaaaPEDIATRICO_M_PROF_ARV_PK")
                .IsClustered(false);

            entity.ToTable("PEDIATRICO_M_PROF_ARV", tb => tb.HasComment("Categorias para [PEDIATRICO_BASALES].[ProfARV]"));

            entity.Property(e => e.IdProfArv)
                .ValueGeneratedNever()
                .HasColumnName("IdProfARV");
            entity.Property(e => e.NomProfArv)
                .HasMaxLength(50)
                .HasColumnName("NomProfARV");
        });

        modelBuilder.Entity<PediatricoMTamanoCrecimiento>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PEDIATRICO_M_TAMANO_CRECIMIENTO", tb => tb.HasComment("Tamaño de crecemiento"));

            entity.Property(e => e.IdTamanoCrecimiento).HasComment("Identificador de la tabla");
            entity.Property(e => e.NomTamanoCrecimiento)
                .HasMaxLength(50)
                .HasComment("Tamaño de crecemiento");
        });

        modelBuilder.Entity<PediatricoMTipoPresentacion>(entity =>
        {
            entity.HasKey(e => e.IdTipoPresentacion)
                .HasName("aaaaaPEDIATRICO_M_TIPO_PRESENTACION_PK")
                .IsClustered(false);

            entity.ToTable("PEDIATRICO_M_TIPO_PRESENTACION", tb => tb.HasComment("Categorias para [PEDIATRICO_BASALES].[TipoPresentacion]"));

            entity.Property(e => e.IdTipoPresentacion).ValueGeneratedNever();
            entity.Property(e => e.NomTipoPresentacion).HasMaxLength(50);
        });

        modelBuilder.Entity<PediatricoMViaParto>(entity =>
        {
            entity.HasKey(e => e.IdViaParto)
                .HasName("aaaaaPEDIATRICO_M_VIA_PARTO_PK")
                .IsClustered(false);

            entity.ToTable("PEDIATRICO_M_VIA_PARTO", tb => tb.HasComment("Categorias para [PEDIATRICO_BASALES].[ViaParto]"));

            entity.Property(e => e.IdViaParto).ValueGeneratedNever();
            entity.Property(e => e.NomViaParto).HasMaxLength(150);
        });

        modelBuilder.Entity<PersonaExt>(entity =>
        {
            entity.HasKey(e => e.IdPersonaExt)
                .HasName("aaaaaPERSONA_EXT_PK")
                .IsClustered(false);

            entity.ToTable("PERSONA_EXT", tb => tb.HasComment("Datos de personas que no son pacientes de hospital."));

            entity.Property(e => e.IdPersonaExt).ValueGeneratedNever();
            entity.Property(e => e.Amniorrexis).HasComment("Amniorrexis [PEDIATRICO_M_AMNIORREXIS]");
            entity.Property(e => e.AnyoProbableInfeccion).HasComment("Añyo probable de infeccion");
            entity.Property(e => e.Apgar).HasComment("Apgar (num)");
            entity.Property(e => e.AspectoLiquido).HasComment("Aspecto líquido amniótico [PEDIATRICO_M_ASPECTO_LIQUIDO]");
            entity.Property(e => e.Baja).HasComment("Nos dice si el paciente es baja o no");
            entity.Property(e => e.Cedula)
                .HasMaxLength(50)
                .HasComment("Cedula");
            entity.Property(e => e.ControlVihiniciadoAqui)
                .HasComment("Control VIH iniciado aqui")
                .HasColumnName("ControlVIHIniciadoAqui");
            entity.Property(e => e.DepartamentoNacimiento).HasComment("Departamento de nacimiento");
            entity.Property(e => e.DepartamentoResidencia).HasComment("Departamento de residencia");
            entity.Property(e => e.Direccion)
                .HasMaxLength(250)
                .HasComment("Direccion");
            entity.Property(e => e.EstadoCivil).HasComment("Estado civil");
            entity.Property(e => e.Etnia).HasComment("Etnia");
            entity.Property(e => e.FactorRh)
                .HasComment("Factor RH")
                .HasColumnName("FactorRH");
            entity.Property(e => e.FechaLactanciaFin)
                .HasComment("Fecha fin de lactancia materna")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaLactanciaInicio)
                .HasComment("Fecha inicio de lactancia materna")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion)
                .HasComment("Fecha y tiempo de modificacion")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaNacimiento)
                .HasComment("Fecha de nacimiento")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaOrientacion)
                .HasComment("Fecha orientacion")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaPositivoConfirmado).HasColumnType("datetime");
            entity.Property(e => e.FechaUltimoVihneg)
                .HasComment("Fecha de ultimo VIH negativo")
                .HasColumnType("datetime")
                .HasColumnName("FechaUltimoVIHNeg");
            entity.Property(e => e.FechaVih)
                .HasComment("Fecha de primero positivo")
                .HasColumnType("datetime")
                .HasColumnName("FechaVIH");
            entity.Property(e => e.GrupoSanguineo).HasComment("Grupo sanguineo");
            entity.Property(e => e.GrupoTransmision).HasComment("Grupo de transmision");
            entity.Property(e => e.Hospital).HasComment("Hospital de antención [M_HOSPITAL]");
            entity.Property(e => e.IdGenero).HasComment("Genero");
            entity.Property(e => e.IdMangua)
                .HasMaxLength(50)
                .HasComment("SDDMMAAPDDMMXXYYNN");
            entity.Property(e => e.IdPaciente).HasComment("Identificador del paciente. Puede ser NULL");
            entity.Property(e => e.LugarOrientacion).HasComment("Lugar de orientacion");
            entity.Property(e => e.LugarVih).HasColumnName("LugarVIH");
            entity.Property(e => e.MunicipioNacimiento).HasComment("Municipio de nacimiento");
            entity.Property(e => e.MunicipioResidencia).HasComment("Municipio de residencia");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasComment("Num de Historia Clinica del paciente")
                .HasColumnName("NHC");
            entity.Property(e => e.NivelEducativo).HasComment("Nivel educativo");
            entity.Property(e => e.NumConsejeria)
                .HasMaxLength(50)
                .HasComment("Numero Consejeria");
            entity.Property(e => e.NumHijos).HasComment("Numero de hijos");
            entity.Property(e => e.NumHospitalaria)
                .HasMaxLength(50)
                .HasComment("Numero Hospitalaria");
            entity.Property(e => e.NumOrdenNacimiento).HasComment("Num orden en nacimiento");
            entity.Property(e => e.OtroTipoCentro)
                .HasMaxLength(50)
                .HasComment("Otro tipo de centro");
            entity.Property(e => e.PaisNacimiento).HasComment("Pais de nacimiento");
            entity.Property(e => e.PaisResidencia).HasComment("Pais de residencia");
            entity.Property(e => e.PrimerApellido)
                .HasMaxLength(50)
                .HasComment("Primer Apellido.");
            entity.Property(e => e.PrimerNombre)
                .HasMaxLength(50)
                .HasComment("Primer Nombre");
            entity.Property(e => e.ProcInvasivos).HasComment("Procedimientos invasivos parto [PEDIATRICO_M_PROC_INVASIVOS]");
            entity.Property(e => e.ProfArv)
                .HasComment("Profilaxis antirretroviral intra parto [PEDIATRICO_M_PROF_ARV]")
                .HasColumnName("ProfARV");
            entity.Property(e => e.RazonTest).HasComment("PAC_M_SITUACIONVIH_RAZON");
            entity.Property(e => e.Religion).HasComment("Religion");
            entity.Property(e => e.Salario)
                .HasMaxLength(50)
                .HasComment("Salario");
            entity.Property(e => e.SaturacionOxigeno).HasComment("Saturación oxigeno en el niño/a (0-100%)");
            entity.Property(e => e.SegundoApellido)
                .HasMaxLength(50)
                .HasComment("Segundo Apellido");
            entity.Property(e => e.SegundoNombre)
                .HasMaxLength(50)
                .HasComment("Segundo Nombre");
            entity.Property(e => e.SituacionLaboral).HasComment("Situacion laboral");
            entity.Property(e => e.TelefonoFijo)
                .HasMaxLength(50)
                .HasComment("Telefono fijo");
            entity.Property(e => e.TelefonoMovil)
                .HasMaxLength(50)
                .HasComment("Telefono movil");
            entity.Property(e => e.TestVihprevio)
                .HasComment("Si tiene test de VIH antes")
                .HasColumnName("TestVIHPrevio");
            entity.Property(e => e.TiempoBolsaRota).HasComment("Tiempo de bolsa rota (minutas)");
            entity.Property(e => e.TipoCentro).HasComment("Tipo de centro en los que se realiza la prueba VIH");
            entity.Property(e => e.TipoPresentacion).HasComment("Tipo de presentación [PEDIATRICO_M_TIPO_PRESENTACION]");
            entity.Property(e => e.TratamientoArvprevio)
                .HasComment("Tratamiento ARV previo")
                .HasColumnName("TratamientoARVPrevio");
            entity.Property(e => e.ViaParto).HasComment("Vía de parto [PEDIATRICO_M_VIA_PARTO]");

            entity.HasOne(d => d.AmniorrexisNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.Amniorrexis)
                .HasConstraintName("PERSONA_EXT_FK17");

            entity.HasOne(d => d.AspectoLiquidoNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.AspectoLiquido)
                .HasConstraintName("PERSONA_EXT_FK20");

            entity.HasOne(d => d.DepartamentoNacimientoNavigation).WithMany(p => p.PersonaExtDepartamentoNacimientoNavigations)
                .HasForeignKey(d => d.DepartamentoNacimiento)
                .HasConstraintName("PERSONA_EXT_FK00");

            entity.HasOne(d => d.DepartamentoResidenciaNavigation).WithMany(p => p.PersonaExtDepartamentoResidenciaNavigations)
                .HasForeignKey(d => d.DepartamentoResidencia)
                .HasConstraintName("PERSONA_EXT_FK01");

            entity.HasOne(d => d.EstadoCivilNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.EstadoCivil)
                .HasConstraintName("PERSONA_EXT_FK06");

            entity.HasOne(d => d.EtniaNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.Etnia)
                .HasConstraintName("PERSONA_EXT_FK07");

            entity.HasOne(d => d.FactorRhNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.FactorRh)
                .HasConstraintName("PERSONA_EXT_FK04");

            entity.HasOne(d => d.GrupoSanguineoNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.GrupoSanguineo)
                .HasConstraintName("PERSONA_EXT_FK09");

            entity.HasOne(d => d.IdGeneroNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.IdGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PERSONA_EXT_FK08");

            entity.HasOne(d => d.MunicipioNacimientoNavigation).WithMany(p => p.PersonaExtMunicipioNacimientoNavigations)
                .HasForeignKey(d => d.MunicipioNacimiento)
                .HasConstraintName("PERSONA_EXT_FK02");

            entity.HasOne(d => d.MunicipioResidenciaNavigation).WithMany(p => p.PersonaExtMunicipioResidenciaNavigations)
                .HasForeignKey(d => d.MunicipioResidencia)
                .HasConstraintName("PERSONA_EXT_FK03");

            entity.HasOne(d => d.NivelEducativoNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.NivelEducativo)
                .HasConstraintName("PERSONA_EXT_FK10");

            entity.HasOne(d => d.PaisNacimientoNavigation).WithMany(p => p.PersonaExtPaisNacimientoNavigations)
                .HasForeignKey(d => d.PaisNacimiento)
                .HasConstraintName("PERSONA_EXT_FK11");

            entity.HasOne(d => d.PaisResidenciaNavigation).WithMany(p => p.PersonaExtPaisResidenciaNavigations)
                .HasForeignKey(d => d.PaisResidencia)
                .HasConstraintName("PERSONA_EXT_FK12");

            entity.HasOne(d => d.ProcInvasivosNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.ProcInvasivos)
                .HasConstraintName("PERSONA_EXT_FK18");

            entity.HasOne(d => d.ProfArvNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.ProfArv)
                .HasConstraintName("PERSONA_EXT_FK19");

            entity.HasOne(d => d.ReligionNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.Religion)
                .HasConstraintName("PERSONA_EXT_FK13");

            entity.HasOne(d => d.SituacionLaboralNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.SituacionLaboral)
                .HasConstraintName("PERSONA_EXT_FK14");

            entity.HasOne(d => d.TipoPresentacionNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.TipoPresentacion)
                .HasConstraintName("PERSONA_EXT_FK16");

            entity.HasOne(d => d.ViaPartoNavigation).WithMany(p => p.PersonaExts)
                .HasForeignKey(d => d.ViaParto)
                .HasConstraintName("PERSONA_EXT_FK15");
        });

        modelBuilder.Entity<SegmentacionEdad>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SegmentacionEdad");

            entity.Property(e => e.IdDimSegmentacionEdad)
                .ValueGeneratedOnAdd()
                .HasColumnName("Id_Dim_SegmentacionEdad");
            entity.Property(e => e.SegmentoEdad)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SignosvitMEstadio>(entity =>
        {
            entity.HasKey(e => e.IdEstadio)
                .HasName("aaaaaSIGNOSVIT_M_ESTADIO_PK")
                .IsClustered(false);

            entity.ToTable("SIGNOSVIT_M_ESTADIO", tb => tb.HasComment("Mantenimiento Estadiajes (CDC/OMS)"));

            entity.Property(e => e.IdEstadio).ValueGeneratedNever();
            entity.Property(e => e.NomEstadio).HasMaxLength(50);
            entity.Property(e => e.TipoEstadio).HasMaxLength(3);
        });

        modelBuilder.Entity<SignosvitMPapanicolau>(entity =>
        {
            entity.HasKey(e => e.IdPapanicolau)
                .HasName("aaaaaSIGNOSVIT_M_PAPANICOLAU_PK")
                .IsClustered(false);

            entity.ToTable("SIGNOSVIT_M_PAPANICOLAU", tb => tb.HasComment("Mantenimiento Papanicolau (utilizado en signos vitales)"));

            entity.Property(e => e.IdPapanicolau).ValueGeneratedNever();
            entity.Property(e => e.NomPapanicolau).HasMaxLength(50);
        });

        modelBuilder.Entity<SignosvitMTipovisitum>(entity =>
        {
            entity.HasKey(e => e.IdTipoVisita)
                .HasName("aaaaaSIGNOSVIT_M_TIPOVISITA_PK")
                .IsClustered(false);

            entity.ToTable("SIGNOSVIT_M_TIPOVISITA", tb => tb.HasComment("Mantenimiento tipos de visita"));

            entity.Property(e => e.IdTipoVisita).ValueGeneratedNever();
            entity.Property(e => e.NomTipoVisita).HasMaxLength(50);
            entity.Property(e => e.TipoVisitaAgrupa)
                .HasMaxLength(2)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Signosvitale>(entity =>
        {
            entity.HasKey(e => e.IdSignosVitales)
                .HasName("aaaaaSIGNOSVITALES_PK")
                .IsClustered(false);

            entity.ToTable("SIGNOSVITALES", tb => tb.HasComment("Datos Signos Vitales"));

            entity.HasIndex(e => e.Karnofsky, "KARNOFSKYSIGNOSVITALES");

            entity.HasIndex(e => e.ParticipaEc, "M_SINONCSIGNOSVITALES");

            entity.HasIndex(e => e.Embarazada, "M_SINONCSIGNOSVITALES1");

            entity.HasIndex(e => e.ProgramaNutricionSupl, "M_SINONCSIGNOSVITALES2");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDSIGNOSVITALES");

            entity.HasIndex(e => e.Estadio, "SIGNOSVIT_M_ESTADIOSIGNOSVITALES");

            entity.HasIndex(e => e.Papanicolau, "SIGNOSVIT_M_PAPANICOLAUSIGNOSVITALES");

            entity.HasIndex(e => e.TipoVisita, "TIPOVISITASIGNOSVITALES");

            entity.Property(e => e.IdSignosVitales).ValueGeneratedNever();
            entity.Property(e => e.AlturaUterina).HasComment("Altura uterina");
            entity.Property(e => e.Fcf)
                .HasComment("FCF")
                .HasColumnName("FCF");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaProximaVisita).HasColumnType("datetime");
            entity.Property(e => e.FechaUltimoPapanicolau).HasColumnType("datetime");
            entity.Property(e => e.FechaVisita).HasColumnType("datetime");
            entity.Property(e => e.FinGestacion).HasColumnType("datetime");
            entity.Property(e => e.Imc).HasColumnName("IMC");
            entity.Property(e => e.InicioGestacion).HasColumnType("datetime");
            entity.Property(e => e.LactanciaMaterna).HasComment("Lactancia materna [M_SINONC]");
            entity.Property(e => e.Medico)
                .HasMaxLength(50)
                .HasComment("Médico");
            entity.Property(e => e.MetodoPlanificacion).HasComment("Metodo de planificación familiar");
            entity.Property(e => e.MotivoConsulta).HasColumnType("ntext");
            entity.Property(e => e.ParticipaEc).HasColumnName("ParticipaEC");
            entity.Property(e => e.PerimCefalico).HasComment("Perímetro cefálico");
            entity.Property(e => e.PesoTalla).HasComment("Peso-Talla");
            entity.Property(e => e.PuntajeZ1).HasComment("PuntajeZ1");
            entity.Property(e => e.PuntajeZ2).HasComment("PuntajeZ2");
            entity.Property(e => e.PuntajeZ3).HasComment("PuntajeZ3");
            entity.Property(e => e.SemanasGestacion).HasComment("Nou! Nov08");
            entity.Property(e => e.TallaEdad).HasComment("Talla-Edad");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.Signosvitales)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("SIGNOSVITALES_FK01");
        });

        modelBuilder.Entity<SignosvitalesPlanificacion>(entity =>
        {
            entity.HasKey(e => e.IdSignosvitalesPlanificacion);

            entity.ToTable("SIGNOSVITALES_PLANIFICACION", tb => tb.HasComment("Metodos addicionales de planificación familiar"));

            entity.Property(e => e.IdSignosvitalesPlanificacion)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla");
            entity.Property(e => e.IdMetodoPlanificacion).HasComment("Identificador del metodo de palnificación familiar");
            entity.Property(e => e.IdSignosVitales).HasComment("Identificador de visita");

            entity.HasOne(d => d.IdMetodoPlanificacionNavigation).WithMany(p => p.SignosvitalesPlanificacions)
                .HasForeignKey(d => d.IdMetodoPlanificacion)
                .HasConstraintName("SIGNOSVITALES_PLANIFICACION_FK01");

            entity.HasOne(d => d.IdSignosVitalesNavigation).WithMany(p => p.SignosvitalesPlanificacions)
                .HasForeignKey(d => d.IdSignosVitales)
                .HasConstraintName("SIGNOSVITALES_PLANIFICACION_FK00");
        });

        modelBuilder.Entity<SignosvitalesT>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SIGNOSVITALES_T");
        });

        modelBuilder.Entity<Sintoma>(entity =>
        {
            entity.HasKey(e => e.IdSintomaPaciente)
                .HasName("aaaaaSINTOMA_PK")
                .IsClustered(false);

            entity.ToTable("SINTOMA");

            entity.HasIndex(e => e.IdSintomaPaciente, "IdSintoma");

            entity.HasIndex(e => e.IdSintomatologia, "IdSintomatologia");

            entity.HasIndex(e => e.IdSintoma, "IdtipoSintoma");

            entity.HasIndex(e => e.IdSintoma, "SINTOMAS_M_SINTOMASINTOMA");

            entity.HasIndex(e => e.IdSintomatologia, "SINTOMATOLOGIASINTOMA");

            entity.Property(e => e.IdSintomaPaciente).ValueGeneratedNever();
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdSintomaNavigation).WithMany(p => p.Sintomas)
                .HasForeignKey(d => d.IdSintoma)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("SINTOMA_FK00");

            entity.HasOne(d => d.IdSintomatologiaNavigation).WithMany(p => p.Sintomas)
                .HasForeignKey(d => d.IdSintomatologia)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("SINTOMA_FK01");
        });

        modelBuilder.Entity<SintomasMSintoma>(entity =>
        {
            entity.HasKey(e => e.IdSintoma)
                .HasName("aaaaaSINTOMAS_M_SINTOMA_PK")
                .IsClustered(false);

            entity.ToTable("SINTOMAS_M_SINTOMA", tb => tb.HasComment("Mantenimiento de síntomas"));

            entity.HasIndex(e => e.TipoSintoma, "SINTOMAS_M_TIPO_SINTOMASSINTOMAS_M_SINTOMA");

            entity.Property(e => e.IdSintoma)
                .ValueGeneratedNever()
                .HasComment("Primeros 2 dígitos: tipo de síntoma, 2 últimos dígitos: Subtipo de síntoma");
            entity.Property(e => e.NomSintoma).HasMaxLength(50);

            entity.HasOne(d => d.TipoSintomaNavigation).WithMany(p => p.SintomasMSintomas)
                .HasForeignKey(d => d.TipoSintoma)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("SINTOMAS_M_SINTOMA_FK00");
        });

        modelBuilder.Entity<SintomasMTipoSintoma>(entity =>
        {
            entity.HasKey(e => e.IdTipoSintoma)
                .HasName("aaaaaSINTOMAS_M_TIPO_SINTOMAS_PK")
                .IsClustered(false);

            entity.ToTable("SINTOMAS_M_TIPO_SINTOMAS", tb => tb.HasComment("Mantenimiento Tipos de Sintomas (zonas)\r\n"));

            entity.HasIndex(e => e.NomTipoSintoma, "SINTOMAS_M_TIPO_SINTOMASTipoSintoma");

            entity.Property(e => e.IdTipoSintoma).ValueGeneratedNever();
            entity.Property(e => e.NomTipoSintoma).HasMaxLength(50);
        });

        modelBuilder.Entity<Sintomatologium>(entity =>
        {
            entity.HasKey(e => e.IdSintomatologia)
                .HasName("aaaaaSINTOMATOLOGIA_PK")
                .IsClustered(false);

            entity.ToTable("SINTOMATOLOGIA", tb => tb.HasComment("Datos síntomas"));

            entity.HasIndex(e => e.IdPaciente, "PAC_IDSINTOMAS");

            entity.Property(e => e.IdSintomatologia).ValueGeneratedNever();
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaSintomatologia).HasColumnType("datetime");
            entity.Property(e => e.ListaSintomas).HasColumnType("ntext");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.Sintomatologia)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("SINTOMATOLOGIA_FK00");
        });

        modelBuilder.Entity<TRange>(entity =>
        {
            entity.HasKey(e => e.RgeId).HasName("PK__t_range__465F914FF4434304");

            entity.ToTable("t_range", "20090811_ranges");

            entity.HasIndex(e => e.RgeFrom, "IX_range_from");

            entity.HasIndex(e => new { e.RgeLength, e.RgeStartdate }, "IX_range_length_startdate");

            entity.HasIndex(e => e.RgeTill, "IX_range_till");

            entity.Property(e => e.RgeId)
                .ValueGeneratedNever()
                .HasColumnName("rge_id");
            entity.Property(e => e.RgeFrom)
                .HasColumnType("datetime")
                .HasColumnName("rge_from");
            entity.Property(e => e.RgeLength)
                .HasComputedColumnSql("(datediff(day,[rge_from],[rge_till]))", false)
                .HasColumnName("rge_length");
            entity.Property(e => e.RgeStartdate)
                .HasComputedColumnSql("(CONVERT([datetime],CONVERT([varchar](10),[rge_from],(101)),(101)))", false)
                .HasColumnType("datetime")
                .HasColumnName("rge_startdate");
            entity.Property(e => e.RgeStuffing)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("rge_stuffing");
            entity.Property(e => e.RgeTill)
                .HasColumnType("datetime")
                .HasColumnName("rge_till");
        });

        modelBuilder.Entity<TblPopulation>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tblPopulation");

            entity.Property(e => e.City)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PopulationInMillions).HasColumnName("Population (in Millions)");
            entity.Property(e => e.State)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TratamientoArv>(entity =>
        {
            entity.HasKey(e => e.IdTratamientoArv)
                .HasName("aaaaaTRATAMIENTO_ARV_PK")
                .IsClustered(false);

            entity.ToTable("TRATAMIENTO_ARV", tb => tb.HasComment("Datos tratamiento con ARV"));

            entity.HasIndex(e => e.Adherencia, "ADHERENCIATRATAMIENTO");

            entity.HasIndex(e => e.Arv, "ARVTRATAMIENTO_ARV");

            entity.HasIndex(e => e.Generico, "M_SINONCTRATAMIENTO_ARV");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDTRATAMIENTO_ARV");

            entity.HasIndex(e => e.MotivoCambio, "TTM_M_MOTIVOCAMBIOTRATAMIENTO_ARV");

            entity.HasIndex(e => e.Presentacion, "TTM_M_PRESENTACIONTRATAMIENTO_ARV");

            entity.HasIndex(e => e.Proveedor, "TTM_M_PROVEEDORTRATAMIENTO_ARV");

            entity.Property(e => e.IdTratamientoArv)
                .ValueGeneratedNever()
                .HasColumnName("IdTratamientoARV");
            entity.Property(e => e.Arv).HasColumnName("ARV");
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.OtroMotivo).HasMaxLength(250);
            entity.Property(e => e.TieneEs)
                .HasComment("Campo calculado que nos dice si tiene Efectos Secundarios")
                .HasColumnName("TieneES");
            entity.Property(e => e.UnidadesDev).HasMaxLength(50);

            entity.HasOne(d => d.AdherenciaNavigation).WithMany(p => p.TratamientoArvs)
                .HasForeignKey(d => d.Adherencia)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_ARV_FK00");

            entity.HasOne(d => d.ArvNavigation).WithMany(p => p.TratamientoArvs)
                .HasForeignKey(d => d.Arv)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_ARV_FK01");

            entity.HasOne(d => d.GenericoNavigation).WithMany(p => p.TratamientoArvs)
                .HasForeignKey(d => d.Generico)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_ARV_FK02");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.TratamientoArvs)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_ARV_FK03");

            entity.HasOne(d => d.MotivoCambioNavigation).WithMany(p => p.TratamientoArvs)
                .HasForeignKey(d => d.MotivoCambio)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_ARV_FK04");

            entity.HasOne(d => d.PresentacionNavigation).WithMany(p => p.TratamientoArvs)
                .HasForeignKey(d => d.Presentacion)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_ARV_FK05");

            entity.HasOne(d => d.ProveedorNavigation).WithMany(p => p.TratamientoArvs)
                .HasForeignKey(d => d.Proveedor)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_ARV_FK06");
        });

        modelBuilder.Entity<TratamientoArvCodigo>(entity =>
        {
            entity.HasKey(e => e.IdTratamientoArvCodigo)
                .HasName("aaaaaTRATAMIENTO_ARV_CODIGO")
                .IsClustered(false);

            entity.ToTable("TRATAMIENTO_ARV_CODIGO", tb => tb.HasComment("Código TAR."));

            entity.Property(e => e.IdTratamientoArvCodigo)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla");
            entity.Property(e => e.CodigoTar)
                .HasMaxLength(250)
                .HasComment("Código TAR");
            entity.Property(e => e.FechaCodigoTar)
                .HasComment("Fecha de cambio de código TAR")
                .HasColumnType("datetime")
                .HasColumnName("FechaCodigoTAR");
            entity.Property(e => e.FechaModificacion)
                .HasComment("Fecha y hora de modificación")
                .HasColumnType("datetime");
            entity.Property(e => e.IdPaciente).HasComment("Identificador del paciente");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.TratamientoArvCodigos)
                .HasForeignKey(d => d.IdPaciente)
                .HasConstraintName("TRATAMIENTO_ARV_CODIGO_FK00");
        });

        modelBuilder.Entity<TratamientoOtro>(entity =>
        {
            entity.HasKey(e => e.IdTratamientoOtro)
                .HasName("aaaaaTRATAMIENTO_OTRO_PK")
                .IsClustered(false);

            entity.ToTable("TRATAMIENTO_OTRO", tb => tb.HasComment("Datos tratamiento con Otros"));

            entity.HasIndex(e => e.Otro, "OTROTRATAMIENTOTRATAMIENTO_OTRO");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDTRATAMIENTO_OTRO");

            entity.Property(e => e.IdTratamientoOtro).ValueGeneratedNever();
            entity.Property(e => e.Dosis).HasComment("Nous camps Nov08");
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.TieneEs)
                .HasComment("Campo calculado que nos dice si tiene Efectos Secundarios")
                .HasColumnName("TieneES");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.TratamientoOtros)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_OTRO_FK01");

            entity.HasOne(d => d.OtroNavigation).WithMany(p => p.TratamientoOtros)
                .HasForeignKey(d => d.Otro)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_OTRO_FK00");
        });

        modelBuilder.Entity<TratamientoProfilaxis>(entity =>
        {
            entity.HasKey(e => e.IdTratamientoProfilaxis)
                .HasName("aaaaaTRATAMIENTO_PROFILAXIS_PK")
                .IsClustered(false);

            entity.ToTable("TRATAMIENTO_PROFILAXIS", tb => tb.HasComment("Datos tratamiento con Profilaxis"));

            entity.HasIndex(e => e.IdPaciente, "PAC_IDTRATAMIENTO_PROFILAXIS");

            entity.HasIndex(e => e.Profilaxis, "PROFILAXISTRATAMIENTO_PROFILAXIS");

            entity.Property(e => e.IdTratamientoProfilaxis).ValueGeneratedNever();
            entity.Property(e => e.Dosis).HasComment("Nous camps Nov08");
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.TieneEs)
                .HasComment("Campo calculado que nos dice si tiene Efectos Secundarios")
                .HasColumnName("TieneES");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.TratamientoProfilaxes)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_PROFILAXIS_FK00");

            entity.HasOne(d => d.ProfilaxisNavigation).WithMany(p => p.TratamientoProfilaxes)
                .HasForeignKey(d => d.Profilaxis)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_PROFILAXIS_FK01");
        });

        modelBuilder.Entity<TratamientoVacuna>(entity =>
        {
            entity.HasKey(e => e.IdTratamientoVacuna)
                .HasName("aaaaaTRATAMIENTO_VACUNA_PK")
                .IsClustered(false);

            entity.ToTable("TRATAMIENTO_VACUNA", tb => tb.HasComment("Datos vacunas paciente"));

            entity.HasIndex(e => e.IdPaciente, "PAC_IDTRATAMIENTO_VACUNA");

            entity.HasIndex(e => e.TipoDosis, "TTM_M_TIPODOSISTRATAMIENTO_VACUNA");

            entity.HasIndex(e => e.Vacuna, "TTM_M_VACUNATRATAMIENTO_VACUNA");

            entity.Property(e => e.IdTratamientoVacuna).ValueGeneratedNever();
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaVacuna).HasColumnType("datetime");
            entity.Property(e => e.TieneEs)
                .HasComment("Campo calculado que nos dice si tiene Efectos Secundarios")
                .HasColumnName("TieneES");
            entity.Property(e => e.TipoDosis).HasComment("Nou Nov08");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.TratamientoVacunas)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_VACUNA_FK00");

            entity.HasOne(d => d.TipoDosisNavigation).WithMany(p => p.TratamientoVacunas)
                .HasForeignKey(d => d.TipoDosis)
                .HasConstraintName("TRATAMIENTO_VACUNA_FK01");

            entity.HasOne(d => d.VacunaNavigation).WithMany(p => p.TratamientoVacunas)
                .HasForeignKey(d => d.Vacuna)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TRATAMIENTO_VACUNA_FK02");
        });

        modelBuilder.Entity<TtmEfectossecundario>(entity =>
        {
            entity.HasKey(e => e.IdEfectoSecundarioTtm)
                .HasName("aaaaaTTM_EFECTOSSECUNDARIOS_PK")
                .IsClustered(false);

            entity.ToTable("TTM_EFECTOSSECUNDARIOS", tb => tb.HasComment("Datos de los efectos secundarios de ttm con ARV"));

            entity.HasIndex(e => e.EfectoSecundario, "TTM_M_EFECTOSECUNDARIOTTM_EFECTOSSECUNDARIOS");

            entity.Property(e => e.IdEfectoSecundarioTtm).ValueGeneratedNever();
            entity.Property(e => e.FechaEfectoSecundario).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.OtroEfectoSecundario).HasMaxLength(50);
            entity.Property(e => e.TipoTtm)
                .HasMaxLength(50)
                .HasComment("Nou camp Nov08. Possibles valors ARV, PRO,OTR, VAC")
                .HasColumnName("TipoTTM");

            entity.HasOne(d => d.EfectoSecundarioNavigation).WithMany(p => p.TtmEfectossecundarios)
                .HasForeignKey(d => d.EfectoSecundario)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TTM_EFECTOSSECUNDARIOS_FK00");
        });

        modelBuilder.Entity<TtmMAdherencium>(entity =>
        {
            entity.HasKey(e => e.IdAdherencia)
                .HasName("aaaaaTTM_M_ADHERENCIA_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_ADHERENCIA", tb => tb.HasComment("Mantenimiento adherencias"));

            entity.Property(e => e.IdAdherencia).ValueGeneratedNever();
            entity.Property(e => e.NomAdherencia).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmMArv>(entity =>
        {
            entity.HasKey(e => e.IdArv)
                .HasName("aaaaaTTM_M_ARV_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_ARV", tb => tb.HasComment("Mantenimiento ARVs"));

            entity.Property(e => e.IdArv)
                .ValueGeneratedNever()
                .HasColumnName("IdARV");
            entity.Property(e => e.An).HasColumnName("AN");
            entity.Property(e => e.Ip).HasColumnName("IP");
            entity.Property(e => e.MedCodigo).HasColumnName("med_codigo");
            entity.Property(e => e.Nan).HasColumnName("NAN");
            entity.Property(e => e.NomArv)
                .HasMaxLength(50)
                .HasColumnName("NomARV");
            entity.Property(e => e.TipoArv)
                .HasMaxLength(50)
                .HasColumnName("TipoARV");
        });

        modelBuilder.Entity<TtmMArvDetalisado>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TTM_M_ARV_detalisado");

            entity.Property(e => e.An).HasColumnName("AN");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.IdArv).HasColumnName("IdARV");
            entity.Property(e => e.Ip).HasColumnName("IP");
            entity.Property(e => e.MedCodigo).HasColumnName("med_codigo");
            entity.Property(e => e.Nan).HasColumnName("NAN");
            entity.Property(e => e.Nom).HasMaxLength(50);
            entity.Property(e => e.NomArv)
                .HasMaxLength(50)
                .HasColumnName("NomARV");
            entity.Property(e => e.TipoArv)
                .HasMaxLength(50)
                .HasColumnName("TipoARV");
        });

        modelBuilder.Entity<TtmMArvEsquema>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TTM_M_ARV_ESQUEMAS");

            entity.Property(e => e.EsqCodigo).HasColumnName("esq_codigo");
        });

        modelBuilder.Entity<TtmMEfectosecundario>(entity =>
        {
            entity.HasKey(e => e.IdEfectoSecundario)
                .HasName("aaaaaTTM_M_EFECTOSECUNDARIO_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_EFECTOSECUNDARIO", tb => tb.HasComment("Mantenimiento efectos secundarios"));

            entity.Property(e => e.IdEfectoSecundario).ValueGeneratedNever();
            entity.Property(e => e.NomEfectoSecundario).HasMaxLength(100);
        });

        modelBuilder.Entity<TtmMFrecuencium>(entity =>
        {
            entity.HasKey(e => e.IdFrecuencia)
                .HasName("aaaaaTTM_M_FRECUENCIA_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_FRECUENCIA", tb => tb.HasComment("Mantenimiento frecuencia de administración del ttm"));

            entity.Property(e => e.IdFrecuencia).ValueGeneratedNever();
            entity.Property(e => e.NomFrecuencia).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmMMotivocambio>(entity =>
        {
            entity.HasKey(e => e.IdMotivoCambio)
                .HasName("aaaaaTTM_M_MOTIVOCAMBIO_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_MOTIVOCAMBIO", tb => tb.HasComment("Mantenimiento motivo cambio del tratamiento"));

            entity.HasIndex(e => e.IdMotivoCambio, "Id");

            entity.Property(e => e.IdMotivoCambio).ValueGeneratedNever();
            entity.Property(e => e.NomMotivoCambio).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmMNivelresistencium>(entity =>
        {
            entity.HasKey(e => e.IdNivelResistencia)
                .HasName("aaaaaTTM_M_NIVELRESISTENCIA_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_NIVELRESISTENCIA", tb => tb.HasComment("Mantenimiento Niveles de Resistencia ARV"));

            entity.HasIndex(e => e.NomNivelResistencia, "TTM_M_VACUNANomVacuna");

            entity.Property(e => e.IdNivelResistencia).ValueGeneratedNever();
            entity.Property(e => e.NomNivelResistencia).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmMOtro>(entity =>
        {
            entity.HasKey(e => e.IdOtroTtm)
                .HasName("aaaaaTTM_M_OTRO_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_OTRO", tb => tb.HasComment("Mantenimiento Otros (ttm)"));

            entity.Property(e => e.IdOtroTtm).ValueGeneratedNever();
            entity.Property(e => e.NomOtroTtm).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmMPresentacion>(entity =>
        {
            entity.HasKey(e => e.IdPresentacion)
                .HasName("aaaaaTTM_M_PRESENTACION_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_PRESENTACION", tb => tb.HasComment("Mantenimiento presentación de los ARVs"));

            entity.Property(e => e.IdPresentacion).ValueGeneratedNever();
            entity.Property(e => e.NomPresentacion).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmMPresentacionArv>(entity =>
        {
            entity.HasKey(e => e.IdPresentacionArv)
                .HasName("aaaaaTTM_M_PRESENTACION_ARV")
                .IsClustered(false);

            entity.ToTable("TTM_M_PRESENTACION_ARV", tb => tb.HasComment("Categorías para TTM_VISITA_FARMACIA_MED.PresentacionARV"));

            entity.Property(e => e.IdPresentacionArv)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla")
                .HasColumnName("IdPresentacionARV");
            entity.Property(e => e.NomPresentacionArv)
                .HasMaxLength(50)
                .HasComment("Nombre de presentación")
                .HasColumnName("NomPresentacionARV");
        });

        modelBuilder.Entity<TtmMProfilaxis>(entity =>
        {
            entity.HasKey(e => e.IdProfilaxis)
                .HasName("aaaaaTTM_M_PROFILAXIS_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_PROFILAXIS", tb => tb.HasComment("Mantenimiento Profilaxis"));

            entity.Property(e => e.IdProfilaxis).ValueGeneratedNever();
            entity.Property(e => e.NomProfilaxis).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmMProveedor>(entity =>
        {
            entity.HasKey(e => e.IdProgramaProveedor)
                .HasName("aaaaaTTM_M_PROVEEDOR_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_PROVEEDOR", tb => tb.HasComment("Mantenimiento programa proveedor"));

            entity.Property(e => e.IdProgramaProveedor).ValueGeneratedNever();
            entity.Property(e => e.NomProgramaProveedor).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmMTipodosi>(entity =>
        {
            entity.HasKey(e => e.IdTipoDosis)
                .HasName("aaaaaTTM_M_TIPODOSIS_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_TIPODOSIS", tb => tb.HasComment("Mantenimiento Tipo Dosis de Vacunas (ttm)"));

            entity.HasIndex(e => e.NomTipoDosis, "TTM_M_VACUNANomVacuna");

            entity.Property(e => e.IdTipoDosis).ValueGeneratedNever();
            entity.Property(e => e.NomTipoDosis).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmMVacuna>(entity =>
        {
            entity.HasKey(e => e.IdVacuna)
                .HasName("aaaaaTTM_M_VACUNA_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_VACUNA", tb => tb.HasComment("Mantenimiento Vacunas (ttm)"));

            entity.HasIndex(e => e.NomVacuna, "TTM_M_VACUNANomVacuna");

            entity.Property(e => e.IdVacuna).ValueGeneratedNever();
            entity.Property(e => e.NomVacuna).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmMViaadministracion>(entity =>
        {
            entity.HasKey(e => e.IdViaAdministracion)
                .HasName("aaaaaTTM_M_VIAADMINISTRACION_PK")
                .IsClustered(false);

            entity.ToTable("TTM_M_VIAADMINISTRACION", tb => tb.HasComment("Mantenimiento via de administración del ttm"));

            entity.Property(e => e.IdViaAdministracion).ValueGeneratedNever();
            entity.Property(e => e.NomViaAdministracion).HasMaxLength(50);
        });

        modelBuilder.Entity<TtmResistencium>(entity =>
        {
            entity.HasKey(e => e.IdResistencia)
                .HasName("aaaaaTTM_RESISTENCIA_PK")
                .IsClustered(false);

            entity.ToTable("TTM_RESISTENCIA", tb => tb.HasComment("Datos de resistencia "));

            entity.HasIndex(e => e.IdPaciente, "IdPaciente");

            entity.HasIndex(e => e.IdPaciente, "PAC_IDTTM_RESISTENCIA");

            entity.Property(e => e.IdResistencia).ValueGeneratedNever();
            entity.Property(e => e.Arv).HasColumnName("ARV");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaTestResistencia).HasColumnType("datetime");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.TtmResistencia)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("TTM_RESISTENCIA_FK00");
        });

        modelBuilder.Entity<TtmVisitaFarmaciaMed>(entity =>
        {
            entity.HasKey(e => e.IdVisitaFarmaciaMed)
                .HasName("aaaaaTTM_VISITA_FARMACIA_MED")
                .IsClustered(false);

            entity.ToTable("TTM_VISITA_FARMACIA_MED", tb => tb.HasComment("Medicamentos de ficha de farmacia"));

            entity.Property(e => e.IdVisitaFarmaciaMed)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla");
            entity.Property(e => e.Cdosis)
                .HasComment("Cantidad de dosis")
                .HasColumnName("CDosis");
            entity.Property(e => e.Desabastecimiento).HasComment("Desabastecimiento");
            entity.Property(e => e.Devuelto).HasComment("Dosis devueltan");
            entity.Property(e => e.FechaModificacion)
                .HasComment("Fecha de modificación")
                .HasColumnType("datetime");
            entity.Property(e => e.Frecuencia).HasComment("Frequencia");
            entity.Property(e => e.IdArv)
                .HasComment("Identificador de ARV")
                .HasColumnName("IdARV");
            entity.Property(e => e.IdVisitaFarmacia).HasComment("Identificador de la tabla TTM_VISITA_FARMACIA");
            entity.Property(e => e.Observaciones).HasComment("Observaciones en texto");
            entity.Property(e => e.PresentacionArv)
                .HasComment("Presentacion")
                .HasColumnName("PresentacionARV");

            entity.HasOne(d => d.DesabastecimientoNavigation).WithMany(p => p.TtmVisitaFarmaciaMeds)
                .HasForeignKey(d => d.Desabastecimiento)
                .HasConstraintName("TTM_VISITA_FARMACIA_MED_FK03");

            entity.HasOne(d => d.FrecuenciaNavigation).WithMany(p => p.TtmVisitaFarmaciaMeds)
                .HasForeignKey(d => d.Frecuencia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TTM_VISITA_FARMACIA_MED_FK02");

            entity.HasOne(d => d.IdArvNavigation).WithMany(p => p.TtmVisitaFarmaciaMeds)
                .HasForeignKey(d => d.IdArv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TTM_VISITA_FARMACIA_MED_FK04");

            entity.HasOne(d => d.IdVisitaFarmaciaNavigation).WithMany(p => p.TtmVisitaFarmaciaMeds)
                .HasForeignKey(d => d.IdVisitaFarmacia)
                .HasConstraintName("TTM_VISITA_FARMACIA_MED_FK00");

            entity.HasOne(d => d.PresentacionArvNavigation).WithMany(p => p.TtmVisitaFarmaciaMeds)
                .HasForeignKey(d => d.PresentacionArv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TTM_VISITA_FARMACIA_MED_FK01");
        });

        modelBuilder.Entity<TtmVisitaFarmaciaMedR>(entity =>
        {
            entity.HasKey(e => e.IdVisitaFarmaciaMed)
                .HasName("aaaaaTTM_VISITA_FARMACIA_MED_R")
                .IsClustered(false);

            entity.ToTable("TTM_VISITA_FARMACIA_MED_R", tb => tb.HasComment("Medicamentos de ficha de farmacia"));

            entity.Property(e => e.IdVisitaFarmaciaMed)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla");
            entity.Property(e => e.Cdosis)
                .HasComment("Cantidad de dosis")
                .HasColumnName("CDosis");
            entity.Property(e => e.Desabastecimiento).HasComment("Desabastecimiento");
            entity.Property(e => e.Devuelto).HasComment("Dosis devueltan");
            entity.Property(e => e.FechaModificacion)
                .HasComment("Fecha de modificación")
                .HasColumnType("datetime");
            entity.Property(e => e.Frecuencia).HasComment("Frequencia");
            entity.Property(e => e.IdMed).HasComment("Identificador de medicamento");
            entity.Property(e => e.IdVisitaFarmacia).HasComment("Identificador de la tabla TTM_VISITA_FARMACIA");
            entity.Property(e => e.Observaciones).HasComment("Observaciones en texto");
            entity.Property(e => e.PresentacionArv)
                .HasComment("Presentacion")
                .HasColumnName("PresentacionARV");

            entity.HasOne(d => d.DesabastecimientoNavigation).WithMany(p => p.TtmVisitaFarmaciaMedRs)
                .HasForeignKey(d => d.Desabastecimiento)
                .HasConstraintName("TTM_VISITA_FARMACIA_MED_R_FK03");

            entity.HasOne(d => d.FrecuenciaNavigation).WithMany(p => p.TtmVisitaFarmaciaMedRs)
                .HasForeignKey(d => d.Frecuencia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TTM_VISITA_FARMACIA_MED_R_FK02");

            entity.HasOne(d => d.IdMedNavigation).WithMany(p => p.TtmVisitaFarmaciaMedRs)
                .HasForeignKey(d => d.IdMed)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TTM_VISITA_FARMACIA_MED_R_FK04");

            entity.HasOne(d => d.IdVisitaFarmaciaNavigation).WithMany(p => p.TtmVisitaFarmaciaMedRs)
                .HasForeignKey(d => d.IdVisitaFarmacia)
                .HasConstraintName("TTM_VISITA_FARMACIA_MED_R_FK00");

            entity.HasOne(d => d.PresentacionArvNavigation).WithMany(p => p.TtmVisitaFarmaciaMedRs)
                .HasForeignKey(d => d.PresentacionArv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TTM_VISITA_FARMACIA_MED_R_FK01");
        });

        modelBuilder.Entity<TtmVisitaFarmacium>(entity =>
        {
            entity.HasKey(e => e.IdVisitaFarmacia)
                .HasName("aaaaaTTM_VISITA_FARMACIA")
                .IsClustered(false);

            entity.ToTable("TTM_VISITA_FARMACIA", tb => tb.HasComment("Ficha de farmacia"));

            entity.Property(e => e.IdVisitaFarmacia)
                .ValueGeneratedNever()
                .HasComment("Identificador de la tabla");
            entity.Property(e => e.Adherencia).HasComment("Adherencia");
            entity.Property(e => e.Cdias)
                .HasComment("Cantidad de dias")
                .HasColumnName("CDias");
            entity.Property(e => e.Fecha1)
                .HasComment("Fecha de toma")
                .HasColumnType("datetime");
            entity.Property(e => e.Fecha2)
                .HasComment("Fecha de devuelta")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion)
                .HasComment("Fecha de modificación")
                .HasColumnType("datetime");
            entity.Property(e => e.IdPaciente).HasComment("Identificador de paciente");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.TtmVisitaFarmacia)
                .HasForeignKey(d => d.IdPaciente)
                .HasConstraintName("TTM_VISITA_FARMACIA_FK00");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario)
                .HasName("aaaaaUSUARIO_PK")
                .IsClustered(false);

            entity.ToTable("USUARIO", tb => tb.HasComment("Datos Usuario (nombre, pwd y rol)"));

            entity.HasIndex(e => e.Procedencia, "PAC_M_PROCEDENCIAUSUARIO");

            entity.HasIndex(e => e.Perfil, "USUARIO_PERFILUSUARIO");

            entity.Property(e => e.IdUsuario).ValueGeneratedNever();
            entity.Property(e => e.Clave).HasMaxLength(50);
            entity.Property(e => e.EsDoctor)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.NomUsuario).HasMaxLength(50);
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.PerfilNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.Perfil)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("USUARIO_FK01");

            entity.HasOne(d => d.ProcedenciaNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.Procedencia)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("USUARIO_FK00");
        });

        modelBuilder.Entity<UsuarioPerfil>(entity =>
        {
            entity.HasKey(e => e.IdPerfil)
                .HasName("aaaaaUSUARIO_PERFIL_PK")
                .IsClustered(false);

            entity.ToTable("USUARIO_PERFIL", tb => tb.HasComment("Mantenimiento perfiles / roles"));

            entity.Property(e => e.IdPerfil).ValueGeneratedNever();
            entity.Property(e => e.NomPerfil).HasMaxLength(50);
        });

        modelBuilder.Entity<V1añoDiagnostico>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_1AñoDiagnostico");

            entity.Property(e => e.Arv).HasColumnName("ARV");
            entity.Property(e => e.Cd4).HasColumnName("CD4");
            entity.Property(e => e.Enfermedad).HasMaxLength(20);
            entity.Property(e => e.Fecha1Visita)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaAnalitica)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaBaja)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaEnfermedad)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaFinArv)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("FechaFinARV");
            entity.Property(e => e.FechaFinProf)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaInicioArv)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("FechaInicioARV");
            entity.Property(e => e.FechaInicioProf)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaNacimiento)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
            entity.Property(e => e.VihcvbDna).HasColumnName("VIHCVbDNA");
        });

        modelBuilder.Entity<VCd4MotivoBaja>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_CD4_MotivoBaja");

            entity.Property(e => e.Cd4).HasColumnName("CD4");
            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
            entity.Property(e => e.IdPacienteA).HasColumnName("IdPaciente_A");
            entity.Property(e => e.IdPacienteMb).HasColumnName("IdPaciente_MB");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
            entity.Property(e => e.NhcA)
                .HasMaxLength(50)
                .HasColumnName("NHC_A");
            entity.Property(e => e.NomMotivoBaja).HasMaxLength(50);
        });

        modelBuilder.Entity<VConsultaPaciente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ConsultaPacientes");

            entity.Property(e => e.AnaliticaAño).HasColumnName("Analitica_AÑO");
            entity.Property(e => e.AnaliticaMes).HasColumnName("Analitica_MES");
            entity.Property(e => e.Azitro)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("AZITRO");
            entity.Property(e => e.Cd4).HasColumnName("CD4");
            entity.Property(e => e.Cohorte).HasMaxLength(2);
            entity.Property(e => e.Esq1)
                .HasMaxLength(50)
                .HasColumnName("ESQ_1");
            entity.Property(e => e.Esq2)
                .HasMaxLength(50)
                .HasColumnName("ESQ_2");
            entity.Property(e => e.Esq3)
                .HasMaxLength(50)
                .HasColumnName("ESQ_3");
            entity.Property(e => e.Esq4)
                .HasMaxLength(50)
                .HasColumnName("ESQ_4");
            entity.Property(e => e.Esq5)
                .HasMaxLength(50)
                .HasColumnName("ESQ_5");
            entity.Property(e => e.Esq6)
                .HasMaxLength(50)
                .HasColumnName("ESQ_6");
            entity.Property(e => e.FechaAnalitica)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaBaja)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaBajaAño).HasColumnName("FechaBaja_AÑO");
            entity.Property(e => e.FechaBajaMes).HasColumnName("FechaBaja_MES");
            entity.Property(e => e.FechaVisita)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaVisitaAño).HasColumnName("FechaVisita_AÑO");
            entity.Property(e => e.FechaVisitaMes).HasColumnName("FechaVisita_MES");
            entity.Property(e => e.Género).HasMaxLength(50);
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
            entity.Property(e => e.NomMotivoBaja).HasMaxLength(50);
            entity.Property(e => e.Tmp)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("TMP");
        });

        modelBuilder.Entity<VConsultaPacientesCv>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ConsultaPacientesCV");

            entity.Property(e => e.AnaliticaAño).HasColumnName("Analitica_AÑO");
            entity.Property(e => e.AnaliticaMes).HasColumnName("Analitica_MES");
            entity.Property(e => e.Azitro)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("AZITRO");
            entity.Property(e => e.Cohorte).HasMaxLength(2);
            entity.Property(e => e.Esq1)
                .HasMaxLength(50)
                .HasColumnName("ESQ_1");
            entity.Property(e => e.Esq2)
                .HasMaxLength(50)
                .HasColumnName("ESQ_2");
            entity.Property(e => e.Esq3)
                .HasMaxLength(50)
                .HasColumnName("ESQ_3");
            entity.Property(e => e.Esq4)
                .HasMaxLength(50)
                .HasColumnName("ESQ_4");
            entity.Property(e => e.Esq5)
                .HasMaxLength(50)
                .HasColumnName("ESQ_5");
            entity.Property(e => e.Esq6)
                .HasMaxLength(50)
                .HasColumnName("ESQ_6");
            entity.Property(e => e.Esqid1).HasColumnName("ESQID_1");
            entity.Property(e => e.Esqid2).HasColumnName("ESQID_2");
            entity.Property(e => e.Esqid3).HasColumnName("ESQID_3");
            entity.Property(e => e.Esqid4).HasColumnName("ESQID_4");
            entity.Property(e => e.Esqid5).HasColumnName("ESQID_5");
            entity.Property(e => e.Esqid6).HasColumnName("ESQID_6");
            entity.Property(e => e.FechaAnalitica)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaBaja)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaBajaAño).HasColumnName("FechaBaja_AÑO");
            entity.Property(e => e.FechaBajaMes).HasColumnName("FechaBaja_MES");
            entity.Property(e => e.FechaVisita)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaVisitaAño).HasColumnName("FechaVisita_AÑO");
            entity.Property(e => e.FechaVisitaMes).HasColumnName("FechaVisita_MES");
            entity.Property(e => e.Género).HasMaxLength(50);
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
            entity.Property(e => e.NomMotivoBaja).HasMaxLength(50);
            entity.Property(e => e.Tmp)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("TMP");
            entity.Property(e => e.VihcvbDna).HasColumnName("VIHCVbDNA");
        });

        modelBuilder.Entity<VCountPacId>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_COUNT_PAC_ID");

            entity.Property(e => e.Cnt).HasColumnName("CNT");
        });

        modelBuilder.Entity<VCvMotivoBaja>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_CV_MotivoBaja");

            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
            entity.Property(e => e.IdPacienteA).HasColumnName("IdPaciente_A");
            entity.Property(e => e.IdPacienteMb).HasColumnName("IdPaciente_MB");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
            entity.Property(e => e.NhcA)
                .HasMaxLength(50)
                .HasColumnName("NHC_A");
            entity.Property(e => e.NomMotivoBaja).HasMaxLength(50);
            entity.Property(e => e.VihcvbDna).HasColumnName("VIHCVbDNA");
        });

        modelBuilder.Entity<VEsquemaActualFechaXpaciente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_EsquemaActualFechaXPaciente");

            entity.Property(e => e.Esqf1)
                .HasColumnType("datetime")
                .HasColumnName("ESQF_1");
            entity.Property(e => e.Esqf2)
                .HasColumnType("datetime")
                .HasColumnName("ESQF_2");
            entity.Property(e => e.Esqf3)
                .HasColumnType("datetime")
                .HasColumnName("ESQF_3");
            entity.Property(e => e.Esqf4)
                .HasColumnType("datetime")
                .HasColumnName("ESQF_4");
            entity.Property(e => e.Esqf5)
                .HasColumnType("datetime")
                .HasColumnName("ESQF_5");
            entity.Property(e => e.Esqf6)
                .HasColumnType("datetime")
                .HasColumnName("ESQF_6");
        });

        modelBuilder.Entity<VEsquemaActualIdxpaciente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_EsquemaActualIDXPaciente");

            entity.Property(e => e.Esqid1).HasColumnName("ESQID_1");
            entity.Property(e => e.Esqid2).HasColumnName("ESQID_2");
            entity.Property(e => e.Esqid3).HasColumnName("ESQID_3");
            entity.Property(e => e.Esqid4).HasColumnName("ESQID_4");
            entity.Property(e => e.Esqid5).HasColumnName("ESQID_5");
            entity.Property(e => e.Esqid6).HasColumnName("ESQID_6");
        });

        modelBuilder.Entity<VEsquemaActualXpaciente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_EsquemaActualXPaciente");

            entity.Property(e => e.Esq1)
                .HasMaxLength(50)
                .HasColumnName("ESQ_1");
            entity.Property(e => e.Esq2)
                .HasMaxLength(50)
                .HasColumnName("ESQ_2");
            entity.Property(e => e.Esq3)
                .HasMaxLength(50)
                .HasColumnName("ESQ_3");
            entity.Property(e => e.Esq4)
                .HasMaxLength(50)
                .HasColumnName("ESQ_4");
            entity.Property(e => e.Esq5)
                .HasMaxLength(50)
                .HasColumnName("ESQ_5");
            entity.Property(e => e.Esq6)
                .HasMaxLength(50)
                .HasColumnName("ESQ_6");
        });

        modelBuilder.Entity<VEsquemasArv>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_Esquemas_ARV");

            entity.Property(e => e.Fecha).HasColumnType("datetime");
        });

        modelBuilder.Entity<VEsquemasArvCodigo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_Esquemas_ARV_Codigo");

            entity.Property(e => e.EsqCodigo).HasColumnName("esq_codigo");
            entity.Property(e => e.EsqTipo).HasColumnName("esq_tipo");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
        });

        modelBuilder.Entity<VEsquemasArvCodigoInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_Esquemas_ARV_Codigo_Info");

            entity.Property(e => e.EsqCodigo).HasColumnName("esq_codigo");
            entity.Property(e => e.EsqTipo).HasColumnName("esq_tipo");
            entity.Property(e => e.Esquema)
                .HasMaxLength(112)
                .IsUnicode(false);
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.LopinavirRitonavir).HasColumnName("Lopinavir_Ritonavir");
        });

        modelBuilder.Entity<VListaPacientesEsquema>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ListaPacientesEsquemas");

            entity.Property(e => e.Esqid1).HasColumnName("ESQID_1");
            entity.Property(e => e.Esqid2).HasColumnName("ESQID_2");
            entity.Property(e => e.Esqid3).HasColumnName("ESQID_3");
            entity.Property(e => e.Esqid4).HasColumnName("ESQID_4");
            entity.Property(e => e.Esqid5).HasColumnName("ESQID_5");
            entity.Property(e => e.Esqid6).HasColumnName("ESQID_6");
            entity.Property(e => e.FechaBaja)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
            entity.Property(e => e.NomMotivoBaja).HasMaxLength(50);
        });

        modelBuilder.Entity<VListaPacientesUltimoCd4>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ListaPacientesUltimoCD4");

            entity.Property(e => e.Cd4).HasColumnName("CD4");
            entity.Property(e => e.FechaAnalitica)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
            entity.Property(e => e.Paciente).HasMaxLength(203);
        });

        modelBuilder.Entity<VMaxFechaAnaliticaCd4>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_MaxFechaAnalitica_CD4");

            entity.Property(e => e.Cd4).HasColumnName("CD4");
            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<VMaxFechaAnaliticaCv>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_MaxFechaAnalitica_CV");

            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
            entity.Property(e => e.VihcvbDna).HasColumnName("VIHCVbDNA");
        });

        modelBuilder.Entity<VMaxFechaAnaliticaPaciente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_MaxFechaAnaliticaPaciente");

            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<VMaxFechaAnaliticaPacienteCv>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_MaxFechaAnaliticaPacienteCV");

            entity.Property(e => e.FechaAnalitica).HasColumnType("datetime");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<VMaxFechaBajaMotivoBaja>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_MaxFechaBaja_MotivoBaja");

            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
        });

        modelBuilder.Entity<VMaxFechaBajaPaciente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_MaxFechaBajaPaciente");

            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
        });

        modelBuilder.Entity<VMaxFechaInicioArv>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_MaxFechaInicioARV");

            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
        });

        modelBuilder.Entity<VMaxFechaVisitaPaciente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_MaxFechaVisitaPaciente");

            entity.Property(e => e.FechaVisita).HasColumnType("datetime");
        });

        modelBuilder.Entity<VProximaVisitum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ProximaVisita");

            entity.Property(e => e.AnioPvisita)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("AnioPVisita");
            entity.Property(e => e.FechaProximaVisita).HasColumnType("datetime");
            entity.Property(e => e.FechaVisita).HasColumnType("datetime");
            entity.Property(e => e.MesPvisita)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("MesPVisita");
            entity.Property(e => e.Visita)
                .HasMaxLength(33)
                .IsUnicode(false)
                .HasColumnName("VISITA");
        });

        modelBuilder.Entity<VUltimaFechaVisitum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_UltimaFechaVisita");

            entity.Property(e => e.FechaVisita).HasColumnType("datetime");
            entity.Property(e => e.IdPacienteV).HasColumnName("IdPaciente_V");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<ValoresPorNhc>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ValoresPorNHC");

            entity.Property(e => e.Nhc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<XCamposOculto>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("X_campos_ocultos");

            entity.Property(e => e.Action).HasColumnName("action");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.NCampo)
                .HasMaxLength(50)
                .HasColumnName("n_campo");
            entity.Property(e => e.NPantalla)
                .HasMaxLength(50)
                .HasColumnName("n_pantalla");
            entity.Property(e => e.NRoot)
                .HasMaxLength(50)
                .HasColumnName("n_root");
            entity.Property(e => e.NSub)
                .HasMaxLength(50)
                .HasColumnName("n_sub");
        });

        modelBuilder.Entity<XDbParam>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("X_DB_Param");

            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.Identificador)
                .HasMaxLength(15)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("identificador");
            entity.Property(e => e.Texto)
                .HasMaxLength(25)
                .HasColumnName("texto");
            entity.Property(e => e.Valor).HasColumnName("valor");
        });

        modelBuilder.Entity<XGestacionConversion>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("X_Gestacion_conversion");

            entity.Property(e => e.FechaFinGestacion).HasColumnType("datetime");
            entity.Property(e => e.FechaInicioGestacion).HasColumnType("datetime");
            entity.Property(e => e.MesesG).HasColumnName("meses_g");
            entity.Property(e => e.Nhc)
                .HasMaxLength(50)
                .HasColumnName("NHC");
        });

        modelBuilder.Entity<XLog>(entity =>
        {
            entity.HasKey(e => e.IdLog);

            entity.ToTable("X_Log");

            entity.Property(e => e.Accion).HasMaxLength(50);
            entity.Property(e => e.Fecha).HasColumnType("smalldatetime");
            entity.Property(e => e.FechaFormulario).HasColumnType("datetime");
            entity.Property(e => e.Tabla).HasMaxLength(50);
        });

        modelBuilder.Entity<XTable>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("X_tables");

            entity.Property(e => e.CampoFecha).HasMaxLength(50);
            entity.Property(e => e.ImportFields).HasColumnName("import_fields");
            entity.Property(e => e.ImportOrder).HasColumnName("import_order");
            entity.Property(e => e.PantallaNombre).HasMaxLength(250);
            entity.Property(e => e.TableName)
                .HasMaxLength(128)
                .HasColumnName("table_name");
            entity.Property(e => e.TableType).HasColumnName("table_type");
            entity.Property(e => e.VbaClass)
                .HasMaxLength(150)
                .HasColumnName("VBA_Class");
            entity.Property(e => e.YFid)
                .HasMaxLength(50)
                .HasColumnName("Y_FID");
            entity.Property(e => e.YId)
                .HasMaxLength(50)
                .HasColumnName("Y_ID");
        });

        modelBuilder.Entity<XfForm>(entity =>
        {
            entity.HasKey(e => e.IdForm);

            entity.ToTable("xf_form");

            entity.Property(e => e.IdForm).HasColumnName("ID_form");
            entity.Property(e => e.CodigoNombre).HasColumnName("codigo_nombre");
            entity.Property(e => e.Identificador).HasMaxLength(10);
            entity.Property(e => e.TypeForm).HasColumnName("type_form");
        });

        modelBuilder.Entity<XfFormItem>(entity =>
        {
            entity.HasKey(e => e.IdItem);

            entity.ToTable("xf_form_item");

            entity.Property(e => e.IdItem).HasColumnName("ID_item");
            entity.Property(e => e.CodigoNombre).HasColumnName("codigo_nombre");
            entity.Property(e => e.Datatype).HasColumnName("datatype");
            entity.Property(e => e.Grupo).HasColumnName("grupo");
            entity.Property(e => e.IdForm).HasColumnName("ID_form");
            entity.Property(e => e.Orden).HasColumnName("orden");

            entity.HasOne(d => d.IdFormNavigation).WithMany(p => p.XfFormItems)
                .HasForeignKey(d => d.IdForm)
                .HasConstraintName("FK_xf_form_item_xf_form");
        });

        modelBuilder.Entity<XfPatientForm>(entity =>
        {
            entity.HasKey(e => e.IdPatientForm);

            entity.ToTable("xf_patient_form");

            entity.Property(e => e.IdPatientForm).HasColumnName("ID_patient_form");
            entity.Property(e => e.Fecha).HasColumnType("smalldatetime");
            entity.Property(e => e.IdForm).HasColumnName("ID_form");

            entity.HasOne(d => d.IdFormNavigation).WithMany(p => p.XfPatientForms)
                .HasForeignKey(d => d.IdForm)
                .HasConstraintName("FK_xf_patient_form_xf_form");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.XfPatientForms)
                .HasForeignKey(d => d.IdPaciente)
                .HasConstraintName("FK_xf_patient_form_PAC_ID");
        });

        modelBuilder.Entity<XfPatientFormaDatum>(entity =>
        {
            entity.HasKey(e => e.IdPatientFormData);

            entity.ToTable("xf_patient_forma_data");

            entity.Property(e => e.IdPatientFormData).HasColumnName("ID_patient_form_data");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.IdItem).HasColumnName("ID_item");
            entity.Property(e => e.IdPatientForm).HasColumnName("ID_patient_form");
            entity.Property(e => e.Valor).HasMaxLength(250);

            entity.HasOne(d => d.IdItemNavigation).WithMany(p => p.XfPatientFormaData)
                .HasForeignKey(d => d.IdItem)
                .HasConstraintName("FK_xf_patient_forma_data_xf_form_item");
        });

        modelBuilder.Entity<XfTexto>(entity =>
        {
            entity.HasKey(e => e.IdTexto);

            entity.ToTable("xf_texto");

            entity.Property(e => e.IdTexto).HasColumnName("ID_texto");
            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Grupo).HasColumnName("grupo");
            entity.Property(e => e.Locale)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("locale");
            entity.Property(e => e.Orden).HasColumnName("orden");
            entity.Property(e => e.Texto)
                .HasMaxLength(250)
                .HasColumnName("texto");
        });

        modelBuilder.Entity<XrIndicadore>(entity =>
        {
            entity.HasKey(e => e.IdIndicador);

            entity.ToTable("XR_Indicadores");

            entity.Property(e => e.IdIndicador).HasColumnName("idIndicador");
            entity.Property(e => e.Calcular).HasMaxLength(50);
            entity.Property(e => e.CodigoMangua)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("CodigoMANGUA");
            entity.Property(e => e.Denumerador).HasMaxLength(50);
            entity.Property(e => e.Descripcion).HasColumnType("text");
            entity.Property(e => e.Nombre).HasMaxLength(255);
            entity.Property(e => e.NombreCorto).HasMaxLength(50);
            entity.Property(e => e.Numerador).HasMaxLength(50);
        });

        modelBuilder.Entity<XrProcedimiento>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("XR_Procedimientos");

            entity.Property(e => e.IdProcedimientos).ValueGeneratedOnAdd();
            entity.Property(e => e.Procedimiento).HasMaxLength(150);
        });

        modelBuilder.Entity<XriEdadGr>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("XRI_EdadGr");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .HasColumnName("descripcion");
            entity.Property(e => e.Grupo).HasColumnName("grupo");
            entity.Property(e => e.IdEdadGr).ValueGeneratedOnAdd();
            entity.Property(e => e.Low).HasColumnName("low");
            entity.Property(e => e.Up).HasColumnName("up");
        });

        modelBuilder.Entity<XriParametro>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("XRI_Parametros");

            entity.HasIndex(e => e.IdPaciente, "Idx_IdPaciente").IsClustered();

            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaIn).HasColumnType("datetime");
            entity.Property(e => e.IdParametros).ValueGeneratedOnAdd();
            entity.Property(e => e.Parameter)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<XriParametrosIndicador>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("XRI_ParametrosIndicador");

            entity.Property(e => e.CodigoMangua)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("CodigoMANGUA");
            entity.Property(e => e.IdParametrosIndicador).ValueGeneratedOnAdd();
            entity.Property(e => e.Parameter)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

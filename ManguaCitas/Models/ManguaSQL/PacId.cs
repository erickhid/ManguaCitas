using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Tabla madre de IDs
/// </summary>
public partial class PacId
{
    /// <summary>
    /// ID Secuencial por código
    /// </summary>
    public int IdPaciente { get; set; }

    /// <summary>
    /// SDDMMAAPDDMMXXYYNN
    /// </summary>
    public string? IdMangua { get; set; }

    /// <summary>
    /// Num de Historia Clinica del paciente
    /// </summary>
    public string? Nhc { get; set; }

    /// <summary>
    /// Hospital del que procede el Paciente
    /// </summary>
    public int? Procedencia { get; set; }

    /// <summary>
    /// Nos dice si el paciente es baja o no
    /// </summary>
    public bool Baja { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Procedencia de base de datos (Sólo la base de datos combinada)
    /// </summary>
    public int? YDbId { get; set; }

    public virtual ICollection<AnaBioquimica> AnaBioquimicas { get; set; } = new List<AnaBioquimica>();

    public virtual ICollection<AnaCitologium> AnaCitologia { get; set; } = new List<AnaCitologium>();

    public virtual ICollection<AnaEspecial> AnaEspecials { get; set; } = new List<AnaEspecial>();

    public virtual ICollection<AnaHematologium> AnaHematologia { get; set; } = new List<AnaHematologium>();

    public virtual ICollection<AnaMicrobiologium> AnaMicrobiologia { get; set; } = new List<AnaMicrobiologium>();

    public virtual ICollection<AnaSerologium> AnaSerologia { get; set; } = new List<AnaSerologium>();

    public virtual ICollection<EnfermedadPac> EnfermedadPacs { get; set; } = new List<EnfermedadPac>();

    public virtual ICollection<Exploracion> Exploracions { get; set; } = new List<Exploracion>();

    public virtual GestacionHistorium? GestacionHistorium { get; set; }

    public virtual ICollection<Gestacion> Gestacions { get; set; } = new List<Gestacion>();

    public virtual ICollection<HistoriaCambio> HistoriaCambios { get; set; } = new List<HistoriaCambio>();

    public virtual ICollection<Imagen> Imagens { get; set; } = new List<Imagen>();

    public virtual ICollection<Ingreso> Ingresos { get; set; } = new List<Ingreso>();

    public virtual ICollection<It> Its { get; set; } = new List<It>();

    public virtual ICollection<Observacione> Observaciones { get; set; } = new List<Observacione>();

    public virtual ICollection<PacBajaEnfContribuyente> PacBajaEnfContribuyentes { get; set; } = new List<PacBajaEnfContribuyente>();

    public virtual ICollection<PacBaja> PacBajas { get; set; } = new List<PacBaja>();

    public virtual PacBasale? PacBasale { get; set; }

    public virtual ICollection<PacConductariesgo> PacConductariesgos { get; set; } = new List<PacConductariesgo>();

    public virtual ICollection<PacInterconsultum> PacInterconsulta { get; set; } = new List<PacInterconsultum>();

    public virtual PacPersonacontacto? PacPersonacontacto { get; set; }

    public virtual ICollection<PacRelacion> PacRelacionIdPacienteANavigations { get; set; } = new List<PacRelacion>();

    public virtual ICollection<PacRelacion> PacRelacionIdPacienteBNavigations { get; set; } = new List<PacRelacion>();

    public virtual PacSituacionvih? PacSituacionvih { get; set; }

    public virtual ICollection<PacSociodemog> PacSociodemogs { get; set; } = new List<PacSociodemog>();

    public virtual ICollection<PacVidasexual> PacVidasexuals { get; set; } = new List<PacVidasexual>();

    public virtual PediatricoBasale? PediatricoBasale { get; set; }

    public virtual PacMProcedencium? ProcedenciaNavigation { get; set; }

    public virtual ICollection<Signosvitale> Signosvitales { get; set; } = new List<Signosvitale>();

    public virtual ICollection<Sintomatologium> Sintomatologia { get; set; } = new List<Sintomatologium>();

    public virtual ICollection<TratamientoArvCodigo> TratamientoArvCodigos { get; set; } = new List<TratamientoArvCodigo>();

    public virtual ICollection<TratamientoArv> TratamientoArvs { get; set; } = new List<TratamientoArv>();

    public virtual ICollection<TratamientoOtro> TratamientoOtros { get; set; } = new List<TratamientoOtro>();

    public virtual ICollection<TratamientoProfilaxis> TratamientoProfilaxes { get; set; } = new List<TratamientoProfilaxis>();

    public virtual ICollection<TratamientoVacuna> TratamientoVacunas { get; set; } = new List<TratamientoVacuna>();

    public virtual ICollection<TtmResistencium> TtmResistencia { get; set; } = new List<TtmResistencium>();

    public virtual ICollection<TtmVisitaFarmacium> TtmVisitaFarmacia { get; set; } = new List<TtmVisitaFarmacium>();

    public virtual ICollection<XfPatientForm> XfPatientForms { get; set; } = new List<XfPatientForm>();
}

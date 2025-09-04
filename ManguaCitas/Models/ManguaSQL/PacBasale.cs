using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos basales del paciente
/// </summary>
public partial class PacBasale
{
    public int IdPaciente { get; set; }

    public string PrimerNombre { get; set; } = null!;

    public string? SegundoNombre { get; set; }

    public string PrimerApellido { get; set; } = null!;

    public string? SegundoApellido { get; set; }

    /// <summary>
    /// nou Nov08
    /// </summary>
    public string? NumHospitalaria { get; set; }

    /// <summary>
    /// nou Nov08
    /// </summary>
    public string? NumConsejeria { get; set; }

    public int IdGenero { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public int? DepartamentoNacimiento { get; set; }

    public int? MunicipioNacimiento { get; set; }

    public int? PaisNacimiento { get; set; }

    public string? Cedula { get; set; }

    public string? Direccion { get; set; }

    public string? TelefonoFijo { get; set; }

    public string? TelefonoMovil { get; set; }

    public int? DepartamentoResidencia { get; set; }

    public int? MunicipioResidencia { get; set; }

    public int? PaisResidencia { get; set; }

    public int? Etnia { get; set; }

    public int? Religion { get; set; }

    public int? EstadoCivil { get; set; }

    public int? NumHijos { get; set; }

    public int? NivelEducativo { get; set; }

    public int? SituacionLaboral { get; set; }

    public string? Salario { get; set; }

    /// <summary>
    /// Setembre2008, es canvia de combo a text.
    /// </summary>
    public string? Medico { get; set; }

    public bool Consentimiento { get; set; }

    /// <summary>
    /// nou Nov08
    /// </summary>
    public int? GrupoSanguineo { get; set; }

    /// <summary>
    /// nou Nov08
    /// </summary>
    public int? FactorRh { get; set; }

    public DateTime? Fecha1Visita { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Estado serologico en momento de ingreso en cohorte [PAC_M_ESTADO_SEROLOGICO]
    /// </summary>
    public int? EstadoSerologicoIngreso { get; set; }

    /// <summary>
    /// 0 - no /1 - confirmado
    /// </summary>
    public int? PositivoConfirmado { get; set; }

    /// <summary>
    /// Fecha de confirmacion. En caso no infectado an ingreso.
    /// </summary>
    public DateTime? FechaPositivoConfirmado { get; set; }

    /// <summary>
    /// Paciente traslado de otro UAI [M_HOSPITAL]
    /// </summary>
    public int? TrasladoDe { get; set; }

    /// <summary>
    /// Numero de historia cliínica en UAI previo
    /// </summary>
    public string? TrasladoNhc { get; set; }

    /// <summary>
    /// Comunidad lingüística
    /// </summary>
    public int? ComunidadLinguistica { get; set; }

    /// <summary>
    /// № de Afiliación IGSS
    /// </summary>
    public string? NumeroIgss { get; set; }

    public string? ColorMedicoCss { get; set; }

    public virtual MComunidadLinguistica? ComunidadLinguisticaNavigation { get; set; }

    public virtual MDepartamento? DepartamentoNacimientoNavigation { get; set; }

    public virtual MDepartamento? DepartamentoResidenciaNavigation { get; set; }

    public virtual PacMEstadocivil? EstadoCivilNavigation { get; set; }

    public virtual PacMEtnium? EtniaNavigation { get; set; }

    public virtual MPositivoNegativo? FactorRhNavigation { get; set; }

    public virtual PacMGruposanguineo? GrupoSanguineoNavigation { get; set; }

    public virtual PacMGenero IdGeneroNavigation { get; set; } = null!;

    public virtual PacId IdPacienteNavigation { get; set; } = null!;

    public virtual MMunicipio? MunicipioNacimientoNavigation { get; set; }

    public virtual MMunicipio? MunicipioResidenciaNavigation { get; set; }

    public virtual PacMNiveleducativo? NivelEducativoNavigation { get; set; }

    public virtual PacMPai? PaisNacimientoNavigation { get; set; }

    public virtual PacMPai? PaisResidenciaNavigation { get; set; }

    public virtual PacMReligion? ReligionNavigation { get; set; }

    public virtual PacMSituacionlaboral? SituacionLaboralNavigation { get; set; }

    public virtual MHospital? TrasladoDeNavigation { get; set; }
}

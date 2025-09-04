using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos sociodemográficos
/// </summary>
public partial class PacSociodemog
{
    public int IdPacSociodemog { get; set; }

    public int IdPaciente { get; set; }

    public DateTime FechaSociodemog { get; set; }

    /// <summary>
    /// Religión
    /// </summary>
    public int? Religion { get; set; }

    /// <summary>
    /// Estado civil
    /// </summary>
    public int? EstadoCivil { get; set; }

    /// <summary>
    /// Numero de hijos
    /// </summary>
    public int? NumHijos { get; set; }

    /// <summary>
    /// Nivel educativo
    /// </summary>
    public int? NivelEducativo { get; set; }

    /// <summary>
    /// Situación laboral
    /// </summary>
    public int? SituacionLaboral { get; set; }

    /// <summary>
    /// Salario
    /// </summary>
    public string? Salario { get; set; }

    /// <summary>
    /// Agricola migrante
    /// </summary>
    public int? AgricolaMigrante { get; set; }

    /// <summary>
    /// Discapacidad
    /// </summary>
    public int? Discapacidad { get; set; }

    /// <summary>
    /// Afiliado a IGSS
    /// </summary>
    public int? Igss { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Años completos de educación
    /// </summary>
    public int? AnosCompletos { get; set; }

    public virtual MDiscapacidad? DiscapacidadNavigation { get; set; }

    public virtual PacMEstadocivil? EstadoCivilNavigation { get; set; }

    public virtual PacId IdPacienteNavigation { get; set; } = null!;

    public virtual MSino? IgssNavigation { get; set; }

    public virtual PacMNiveleducativo? NivelEducativoNavigation { get; set; }

    public virtual PacMReligion? ReligionNavigation { get; set; }

    public virtual PacMSituacionlaboral? SituacionLaboralNavigation { get; set; }
}

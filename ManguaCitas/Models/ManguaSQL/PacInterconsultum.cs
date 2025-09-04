using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Interconsultas
/// </summary>
public partial class PacInterconsultum
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdInterconsulta { get; set; }

    /// <summary>
    /// Identificador del paciente
    /// </summary>
    public int IdPaciente { get; set; }

    /// <summary>
    /// Fecha de interconsulta
    /// </summary>
    public DateTime FechaInterconsulta { get; set; }

    /// <summary>
    /// Tipo de interconsulta
    /// </summary>
    public int? InterconsultaTipo { get; set; }

    public int? InterconsultaInterna { get; set; }

    /// <summary>
    /// Comentario
    /// </summary>
    public string? Comentario { get; set; }

    /// <summary>
    /// Fecha y tiempo de modificación
    /// </summary>
    public DateTime? FechaModificacion { get; set; }

    public virtual PacId IdPacienteNavigation { get; set; } = null!;

    public virtual MSino? InterconsultaInternaNavigation { get; set; }

    public virtual PacInterconsultaMTipo? InterconsultaTipoNavigation { get; set; }
}

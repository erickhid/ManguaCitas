using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Citología
/// </summary>
public partial class AnaCitologium
{
    /// <summary>
    /// Identificador de tabla
    /// </summary>
    public int IdAnalitica { get; set; }

    /// <summary>
    /// Identificador del paciente
    /// </summary>
    public int? IdPaciente { get; set; }

    /// <summary>
    /// Fecha de la prueba
    /// </summary>
    public DateTime? FechaAnalitica { get; set; }

    /// <summary>
    /// Papanicolau
    /// </summary>
    public int? Papanicolau { get; set; }

    /// <summary>
    /// Prueba IVAA
    /// </summary>
    public int? Ivaa { get; set; }

    /// <summary>
    /// Fecha y tiempo de modificación
    /// </summary>
    public DateTime? FechaModificacion { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual MPositivoNegativo? IvaaNavigation { get; set; }

    public virtual SignosvitMPapanicolau? PapanicolauNavigation { get; set; }
}

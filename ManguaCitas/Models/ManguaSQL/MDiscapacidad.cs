using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Discapacidad
/// </summary>
public partial class MDiscapacidad
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdDiscapacidad { get; set; }

    /// <summary>
    /// Nombre de discapacidad
    /// </summary>
    public string? NomDiscapacidad { get; set; }

    public virtual ICollection<PacSociodemog> PacSociodemogs { get; set; } = new List<PacSociodemog>();
}

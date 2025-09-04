using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Comunidad lingüística
/// </summary>
public partial class MComunidadLinguistica
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdComunidadLinguistica { get; set; }

    /// <summary>
    /// Nombre de comunidad lingüística
    /// </summary>
    public string? NomComunidadLinguistica { get; set; }

    public virtual ICollection<PacBasale> PacBasales { get; set; } = new List<PacBasale>();
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Tipo de interconsulta
/// </summary>
public partial class PacInterconsultaMTipo
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdInterconsultaTipo { get; set; }

    /// <summary>
    /// Nombre tipo de interconsulta
    /// </summary>
    public string? NomInterconsultaTipo { get; set; }

    public virtual ICollection<PacInterconsultum> PacInterconsulta { get; set; } = new List<PacInterconsultum>();
}

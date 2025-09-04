using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento valores N, A, NR
/// </summary>
public partial class MNanr
{
    public int IdNanr { get; set; }

    public string? NomNanr { get; set; }

    public virtual ICollection<Imagen> Imagens { get; set; } = new List<Imagen>();
}

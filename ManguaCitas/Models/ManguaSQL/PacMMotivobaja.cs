using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento motivos de baja
/// </summary>
public partial class PacMMotivobaja
{
    public int IdMotivoBaja { get; set; }

    public string? NomMotivoBaja { get; set; }

    public virtual ICollection<PacBaja> PacBajas { get; set; } = new List<PacBaja>();
}

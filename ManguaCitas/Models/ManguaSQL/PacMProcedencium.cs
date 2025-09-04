using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento procedencia (hospitales donde estará mangua)
/// </summary>
public partial class PacMProcedencium
{
    public int IdProcedencia { get; set; }

    public string? NomProcedencia { get; set; }

    public virtual ICollection<PacId> PacIds { get; set; } = new List<PacId>();

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}

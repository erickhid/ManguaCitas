using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Enfermedades
/// </summary>
public partial class MEnfermedadCim10
{
    public string IdEnfermedadCim10 { get; set; } = null!;

    public string? NomEnfermedadCim10 { get; set; }

    public virtual ICollection<PacBajaEnfContribuyente> PacBajaEnfContribuyentes { get; set; } = new List<PacBajaEnfContribuyente>();
}

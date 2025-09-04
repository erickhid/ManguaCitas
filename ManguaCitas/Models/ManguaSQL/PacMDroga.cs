using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento drogas
/// </summary>
public partial class PacMDroga
{
    public int IdDroga { get; set; }

    public string? NomDroga { get; set; }

    public virtual ICollection<GestacionAlcDroga> GestacionAlcDrogas { get; set; } = new List<GestacionAlcDroga>();

    public virtual ICollection<PacDroga> PacDrogas { get; set; } = new List<PacDroga>();
}

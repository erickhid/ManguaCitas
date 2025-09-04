using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Etnias
/// </summary>
public partial class PacMEtnium
{
    public int IdEtnia { get; set; }

    public string? NomEtnia { get; set; }

    public virtual ICollection<PacBasale> PacBasales { get; set; } = new List<PacBasale>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento religiones
/// </summary>
public partial class PacMReligion
{
    public int IdReligion { get; set; }

    public string? NomReligion { get; set; }

    public virtual ICollection<PacBasale> PacBasales { get; set; } = new List<PacBasale>();

    public virtual ICollection<PacSociodemog> PacSociodemogs { get; set; } = new List<PacSociodemog>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}

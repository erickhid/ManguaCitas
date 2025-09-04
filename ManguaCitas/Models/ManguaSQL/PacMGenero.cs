using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Género (hombre, mujer)
/// </summary>
public partial class PacMGenero
{
    public int IdGenero { get; set; }

    public string? NomGenero { get; set; }

    public virtual ICollection<PacBasale> PacBasales { get; set; } = new List<PacBasale>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}

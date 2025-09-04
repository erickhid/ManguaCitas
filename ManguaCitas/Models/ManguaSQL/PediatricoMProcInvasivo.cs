using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Categorias para [PEDIATRICO_BASALES].[ProcInvasivos]
/// </summary>
public partial class PediatricoMProcInvasivo
{
    public int IdProcInvasivos { get; set; }

    public string? NomProcInvasivos { get; set; }

    public virtual ICollection<PediatricoBasale> PediatricoBasales { get; set; } = new List<PediatricoBasale>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}

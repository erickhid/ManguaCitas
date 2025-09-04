using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Categorias para [PEDIATRICO_BASALES].[ProfARV]
/// </summary>
public partial class PediatricoMProfArv
{
    public int IdProfArv { get; set; }

    public string? NomProfArv { get; set; }

    public virtual ICollection<PediatricoBasale> PediatricoBasales { get; set; } = new List<PediatricoBasale>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}

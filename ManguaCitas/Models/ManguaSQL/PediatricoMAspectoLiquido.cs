using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Categorias para [PEDIATRICO_BASALES].[AspectoLiquido]
/// </summary>
public partial class PediatricoMAspectoLiquido
{
    public int IdAspectoLiquido { get; set; }

    public string? NomAspectoLiquido { get; set; }

    public virtual ICollection<PediatricoBasale> PediatricoBasales { get; set; } = new List<PediatricoBasale>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}

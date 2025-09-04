using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Categorias para [PEDIATRICO_BASALES].[TipoPresentacion]
/// </summary>
public partial class PediatricoMTipoPresentacion
{
    public int IdTipoPresentacion { get; set; }

    public string? NomTipoPresentacion { get; set; }

    public virtual ICollection<PediatricoBasale> PediatricoBasales { get; set; } = new List<PediatricoBasale>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}

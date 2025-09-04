using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Categorias para [PEDIATRICO_BASALES].[ViaParto]
/// </summary>
public partial class PediatricoMViaParto
{
    public int IdViaParto { get; set; }

    public string? NomViaParto { get; set; }

    public virtual ICollection<PediatricoBasale> PediatricoBasales { get; set; } = new List<PediatricoBasale>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento alteraciones en exploracion fisica
/// </summary>
public partial class ExpMAlteracione
{
    public int IdAlteraciones { get; set; }

    public string? NomAlteraciones { get; set; }

    public int? Tipo { get; set; }

    public virtual ICollection<ExpAlteracion> ExpAlteracions { get; set; } = new List<ExpAlteracion>();

    public virtual ExpMTipoexploracion? TipoNavigation { get; set; }
}

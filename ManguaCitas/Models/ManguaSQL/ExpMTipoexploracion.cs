using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento tipos de exploraciones físicas
/// </summary>
public partial class ExpMTipoexploracion
{
    public int IdExploracion { get; set; }

    public string? NomExploracion { get; set; }

    public virtual ICollection<ExpMAlteracione> ExpMAlteraciones { get; set; } = new List<ExpMAlteracione>();

    public virtual ICollection<ExpOtraAlteracion> ExpOtraAlteracions { get; set; } = new List<ExpOtraAlteracion>();
}

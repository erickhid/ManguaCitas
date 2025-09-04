using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Categorias para [GESTACION].[LugarFinGestacon]
/// </summary>
public partial class GestacionMLugarFin
{
    public int IdLugarFin { get; set; }

    public string? NomLugarFin { get; set; }

    public virtual ICollection<Gestacion> Gestacions { get; set; } = new List<Gestacion>();
}

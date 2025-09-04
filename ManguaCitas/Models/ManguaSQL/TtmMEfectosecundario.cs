using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento efectos secundarios
/// </summary>
public partial class TtmMEfectosecundario
{
    public int IdEfectoSecundario { get; set; }

    public string? NomEfectoSecundario { get; set; }

    public virtual ICollection<TtmEfectossecundario> TtmEfectossecundarios { get; set; } = new List<TtmEfectossecundario>();
}

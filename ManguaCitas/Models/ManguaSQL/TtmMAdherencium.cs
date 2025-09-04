using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento adherencias
/// </summary>
public partial class TtmMAdherencium
{
    public int IdAdherencia { get; set; }

    public string? NomAdherencia { get; set; }

    public virtual ICollection<TratamientoArv> TratamientoArvs { get; set; } = new List<TratamientoArv>();
}

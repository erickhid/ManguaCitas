using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Otros (ttm)
/// </summary>
public partial class TtmMOtro
{
    public int IdOtroTtm { get; set; }

    public string? NomOtroTtm { get; set; }

    public virtual ICollection<TratamientoOtro> TratamientoOtros { get; set; } = new List<TratamientoOtro>();
}

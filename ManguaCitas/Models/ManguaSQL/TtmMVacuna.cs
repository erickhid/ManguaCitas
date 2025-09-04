using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Vacunas (ttm)
/// </summary>
public partial class TtmMVacuna
{
    public int IdVacuna { get; set; }

    public string? NomVacuna { get; set; }

    public virtual ICollection<TratamientoVacuna> TratamientoVacunas { get; set; } = new List<TratamientoVacuna>();
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Tipo Dosis de Vacunas (ttm)
/// </summary>
public partial class TtmMTipodosi
{
    public int IdTipoDosis { get; set; }

    public string? NomTipoDosis { get; set; }

    public virtual ICollection<TratamientoVacuna> TratamientoVacunas { get; set; } = new List<TratamientoVacuna>();
}

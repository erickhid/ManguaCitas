using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento frecuencia de administración del ttm
/// </summary>
public partial class TtmMFrecuencium
{
    public int IdFrecuencia { get; set; }

    public string? NomFrecuencia { get; set; }

    public int? PorDia { get; set; }

    public virtual ICollection<TtmVisitaFarmaciaMedR> TtmVisitaFarmaciaMedRs { get; set; } = new List<TtmVisitaFarmaciaMedR>();

    public virtual ICollection<TtmVisitaFarmaciaMed> TtmVisitaFarmaciaMeds { get; set; } = new List<TtmVisitaFarmaciaMed>();
}

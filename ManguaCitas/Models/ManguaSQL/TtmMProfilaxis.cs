using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Profilaxis
/// </summary>
public partial class TtmMProfilaxis
{
    public int IdProfilaxis { get; set; }

    public string? NomProfilaxis { get; set; }

    public virtual ICollection<TratamientoProfilaxis> TratamientoProfilaxes { get; set; } = new List<TratamientoProfilaxis>();

    public virtual ICollection<TtmVisitaFarmaciaMedR> TtmVisitaFarmaciaMedRs { get; set; } = new List<TtmVisitaFarmaciaMedR>();
}

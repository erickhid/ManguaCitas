using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento ARVs
/// </summary>
public partial class TtmMArv
{
    public int IdArv { get; set; }

    public string? NomArv { get; set; }

    public string? TipoArv { get; set; }

    public byte? Ip { get; set; }

    public byte? An { get; set; }

    public byte? Nan { get; set; }

    public int? Tipo { get; set; }

    public double? MedCodigo { get; set; }

    public virtual ICollection<TratamientoArv> TratamientoArvs { get; set; } = new List<TratamientoArv>();

    public virtual ICollection<TtmVisitaFarmaciaMed> TtmVisitaFarmaciaMeds { get; set; } = new List<TtmVisitaFarmaciaMed>();
}

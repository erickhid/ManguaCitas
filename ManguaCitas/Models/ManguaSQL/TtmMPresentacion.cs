using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento presentación de los ARVs
/// </summary>
public partial class TtmMPresentacion
{
    public int IdPresentacion { get; set; }

    public string? NomPresentacion { get; set; }

    public virtual ICollection<TratamientoArv> TratamientoArvs { get; set; } = new List<TratamientoArv>();
}

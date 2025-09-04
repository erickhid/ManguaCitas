using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento motivo cambio del tratamiento
/// </summary>
public partial class TtmMMotivocambio
{
    public int IdMotivoCambio { get; set; }

    public string? NomMotivoCambio { get; set; }

    public virtual ICollection<TratamientoArv> TratamientoArvs { get; set; } = new List<TratamientoArv>();
}

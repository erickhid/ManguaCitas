using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento programa proveedor
/// </summary>
public partial class TtmMProveedor
{
    public int IdProgramaProveedor { get; set; }

    public string? NomProgramaProveedor { get; set; }

    public virtual ICollection<TratamientoArv> TratamientoArvs { get; set; } = new List<TratamientoArv>();
}

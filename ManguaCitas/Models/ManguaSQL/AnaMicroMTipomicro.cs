using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento tipos de microbios
/// </summary>
public partial class AnaMicroMTipomicro
{
    public int IdTipoMicro { get; set; }

    public string? NomTipoMicro { get; set; }

    public virtual ICollection<AnaMicroMMicroorganismo> AnaMicroMMicroorganismos { get; set; } = new List<AnaMicroMMicroorganismo>();
}

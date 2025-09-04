using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Positivo (&gt;=5), Negativo (&lt;5)
/// </summary>
public partial class MPpd
{
    public int IdPpd { get; set; }

    public string? NomPpd { get; set; }
}

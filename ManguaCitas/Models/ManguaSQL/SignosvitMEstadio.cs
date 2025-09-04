using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Estadiajes (CDC/OMS)
/// </summary>
public partial class SignosvitMEstadio
{
    public int IdEstadio { get; set; }

    public string? NomEstadio { get; set; }

    public string? TipoEstadio { get; set; }
}

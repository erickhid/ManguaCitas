using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento valors Karnofsky
/// </summary>
public partial class PacMKarnofsky
{
    public int IdKarnofsky { get; set; }

    public string? NomKarnofsky { get; set; }

    public string? Contenido { get; set; }
}

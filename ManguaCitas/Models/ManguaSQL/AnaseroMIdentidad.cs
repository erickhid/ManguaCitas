using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Identidad, Identidad Parcial (a serologia)
/// </summary>
public partial class AnaseroMIdentidad
{
    public int IdIdentidad { get; set; }

    public string? NomIdentidad { get; set; }
}

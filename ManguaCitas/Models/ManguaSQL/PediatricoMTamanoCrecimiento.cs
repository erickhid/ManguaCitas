using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Tamaño de crecemiento
/// </summary>
public partial class PediatricoMTamanoCrecimiento
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdTamanoCrecimiento { get; set; }

    /// <summary>
    /// Tamaño de crecemiento
    /// </summary>
    public string NomTamanoCrecimiento { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento tipos de parejas sexuales
/// </summary>
public partial class PacMTipoparejasexual
{
    public int IdTipoPareja { get; set; }

    public string? NomTipoPareja { get; set; }
}

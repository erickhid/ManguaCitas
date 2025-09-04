using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento tipos de visita
/// </summary>
public partial class SignosvitMTipovisitum
{
    public int IdTipoVisita { get; set; }

    public string? NomTipoVisita { get; set; }

    public string? TipoVisitaAgrupa { get; set; }
}

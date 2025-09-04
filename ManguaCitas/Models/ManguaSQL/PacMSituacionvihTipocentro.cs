using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento tipos de centros en los que se realiza la prueba VIH
/// </summary>
public partial class PacMSituacionvihTipocentro
{
    public int IdTipoCentro { get; set; }

    public string? NomTipoCentro { get; set; }
}

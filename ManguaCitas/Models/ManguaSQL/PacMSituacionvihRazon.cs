using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Motivo por el que se realiza el test de VIH
/// </summary>
public partial class PacMSituacionvihRazon
{
    public int IdRazonTest { get; set; }

    public string? NomRazonTest { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Microbiologia Procedimientos (tipo de muestra)
/// </summary>
public partial class AnaMicroMProcedimiento
{
    public int IdProcedimiento { get; set; }

    public string? NomProcedimiento { get; set; }
}

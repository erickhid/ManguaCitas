using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Ingresos Otros Motivos
/// </summary>
public partial class MMotivosIngreso
{
    public string IdMotivo { get; set; } = null!;

    public string? NomMotivo { get; set; }
}

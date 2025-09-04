using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Enfermedades Definitorias
/// </summary>
public partial class MEnfermedadDefinitorium
{
    public string IdEnfermedadDefinitoria { get; set; } = null!;

    public string? NomEnfermedadDefinitoria { get; set; }
}

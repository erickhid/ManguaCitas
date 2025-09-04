using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Enfermedades Relacionadas
/// </summary>
public partial class MEnfermedadRelacionadum
{
    public string IdEnfermedadRelacionada { get; set; } = null!;

    public string? NomEnfermedadRelacionada { get; set; }
}

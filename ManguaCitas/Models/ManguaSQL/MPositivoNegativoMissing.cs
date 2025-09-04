using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Positivo, Negativo, Missing
/// </summary>
public partial class MPositivoNegativoMissing
{
    public int IdPositivoNegativoMissing { get; set; }

    public string? NomPositivoNegativoMissing { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Positivo, Negativo, Desconocido (utilizado en estado sero de la pareja)
/// </summary>
public partial class MPositivoNegativoDesc
{
    public int IdPositivoNegativoDesc { get; set; }

    public string? NomPositivoNegativoDesc { get; set; }
}

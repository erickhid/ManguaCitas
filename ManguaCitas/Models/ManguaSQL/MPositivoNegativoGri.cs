using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Positivo, Negativo, No específico (se usa en algunas hepatitis)
/// 
/// </summary>
public partial class MPositivoNegativoGri
{
    public int IdPositivoNegativoGris { get; set; }

    public string? NomPositivoNegativoGris { get; set; }
}

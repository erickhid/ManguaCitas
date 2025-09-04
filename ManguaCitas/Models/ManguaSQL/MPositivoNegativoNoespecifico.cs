using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Positivo, Negativo, No específico (se usa en hepatitis)
/// 
/// </summary>
public partial class MPositivoNegativoNoespecifico
{
    public int IdPositivoNegativoNoEspecifico { get; set; }

    public string? NomPositivoNegativoNoEspecifico { get; set; }
}

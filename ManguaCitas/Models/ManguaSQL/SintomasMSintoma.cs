using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento de síntomas
/// </summary>
public partial class SintomasMSintoma
{
    /// <summary>
    /// Primeros 2 dígitos: tipo de síntoma, 2 últimos dígitos: Subtipo de síntoma
    /// </summary>
    public int IdSintoma { get; set; }

    public int? TipoSintoma { get; set; }

    public string? NomSintoma { get; set; }

    public virtual ICollection<Sintoma> Sintomas { get; set; } = new List<Sintoma>();

    public virtual SintomasMTipoSintoma? TipoSintomaNavigation { get; set; }
}

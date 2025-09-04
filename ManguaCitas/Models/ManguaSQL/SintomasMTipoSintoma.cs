using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Tipos de Sintomas (zonas)
/// 
/// </summary>
public partial class SintomasMTipoSintoma
{
    public int IdTipoSintoma { get; set; }

    public string? NomTipoSintoma { get; set; }

    public virtual ICollection<SintomasMSintoma> SintomasMSintomas { get; set; } = new List<SintomasMSintoma>();
}

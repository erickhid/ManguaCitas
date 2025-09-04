using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Categorias para [GESTACION].[ResultadoEmbarazo]
/// </summary>
public partial class GestacionMResultadoEmbarazo
{
    public int IdResultadoEmbarazo { get; set; }

    public string? NomResultadoEmbarazo { get; set; }

    public virtual ICollection<Gestacion> Gestacions { get; set; } = new List<Gestacion>();
}

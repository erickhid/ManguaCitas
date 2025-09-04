using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Categorias para [GESTACION].[MotivoInterrupcion]
/// </summary>
public partial class GestacionMMotivoInterrupcion
{
    public int IdMotivoInterrupcion { get; set; }

    public string? NomMotivoInterrupcion { get; set; }

    public virtual ICollection<Gestacion> Gestacions { get; set; } = new List<Gestacion>();
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class PacRelacionMTipo
{
    public int IdTipoRelacion { get; set; }

    public string NomRelacionAb { get; set; } = null!;

    public string NomRelacionBa { get; set; } = null!;

    public byte Genero { get; set; }

    public int InversId { get; set; }

    public virtual ICollection<PacRelacion> PacRelacions { get; set; } = new List<PacRelacion>();
}

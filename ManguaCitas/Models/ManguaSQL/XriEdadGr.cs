using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XriEdadGr
{
    public int IdEdadGr { get; set; }

    public int? Codigo { get; set; }

    public int? Grupo { get; set; }

    public int? Low { get; set; }

    public int? Up { get; set; }

    public string? Descripcion { get; set; }
}

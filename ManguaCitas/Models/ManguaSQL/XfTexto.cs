using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XfTexto
{
    public int IdTexto { get; set; }

    public int Codigo { get; set; }

    public int? Grupo { get; set; }

    public int? Orden { get; set; }

    public string Locale { get; set; } = null!;

    public string? Texto { get; set; }
}

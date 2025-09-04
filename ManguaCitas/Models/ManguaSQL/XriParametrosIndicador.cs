using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XriParametrosIndicador
{
    public int IdParametrosIndicador { get; set; }

    public string? CodigoMangua { get; set; }

    public string? Parameter { get; set; }

    public byte? Numerador { get; set; }

    public byte? Calcular { get; set; }

    public byte? No { get; set; }
}

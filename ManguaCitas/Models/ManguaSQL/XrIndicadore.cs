using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XrIndicadore
{
    public int IdIndicador { get; set; }

    public string? CodigoMangua { get; set; }

    public string? NombreCorto { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public string? Denumerador { get; set; }

    public string? Numerador { get; set; }

    public string? Calcular { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class SegmentacionEdad
{
    public int IdDimSegmentacionEdad { get; set; }

    public string? SegmentoEdad { get; set; }

    public int? Minimo { get; set; }

    public int? Maximo { get; set; }
}

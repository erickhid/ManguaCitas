using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento combinación ARVs que forman pautas correctas
/// </summary>
public partial class EsquemaCorrecto1
{
    public int IdEsquema { get; set; }

    public string? NomEsquema { get; set; }

    public string? Arv1 { get; set; }

    public string? Arv2 { get; set; }

    public string? Arv3 { get; set; }
}

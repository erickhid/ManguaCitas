using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class CambiosEsquema
{
    public int Id { get; set; }

    public string Nhc { get; set; } = null!;

    public DateOnly? FechaEntrega { get; set; }

    public int? IdEsquema { get; set; }

    public int? EsquemaCambio { get; set; }

    public string? AnalisisCambio { get; set; }

    public string? DetalleCambioEsquema { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class ListaAdherencia
{
    public int Id { get; set; }

    public int? IdPaciente { get; set; }

    public string? Nhc { get; set; }

    public decimal? Adherencia { get; set; }

    public int? IdAutoAdherencia { get; set; }

    public string? AutoAdherencia { get; set; }

    public int? Anio { get; set; }

    public int? Mes { get; set; }

    public DateOnly? FechaAdherencia { get; set; }
}

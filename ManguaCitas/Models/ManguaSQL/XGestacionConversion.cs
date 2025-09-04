using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XGestacionConversion
{
    public int IdGestacion { get; set; }

    public int? IdPaciente { get; set; }

    public string? Nhc { get; set; }

    public DateTime? FechaInicioGestacion { get; set; }

    public DateTime? FechaFinGestacion { get; set; }

    public string? Mensaje { get; set; }

    public int? MesesG { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class VProximaVisitum
{
    public int? IdPaciente { get; set; }

    public DateTime? FechaVisita { get; set; }

    public DateTime? FechaProximaVisita { get; set; }

    public string? MesPvisita { get; set; }

    public string? AnioPvisita { get; set; }

    public string? Visita { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class VUltimaFechaVisitum
{
    public string? Nhc { get; set; }

    public int IdPaciente { get; set; }

    public int? IdPacienteV { get; set; }

    public DateTime? FechaVisita { get; set; }
}

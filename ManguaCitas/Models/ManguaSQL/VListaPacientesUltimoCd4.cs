using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class VListaPacientesUltimoCd4
{
    public int? Cohorte { get; set; }

    public string? Nhc { get; set; }

    public string? Paciente { get; set; }

    public int IdGenero { get; set; }

    public int? Edad { get; set; }

    public int? MotivoBaja { get; set; }

    public string? FechaAnalitica { get; set; }

    public double? Cd4 { get; set; }
}

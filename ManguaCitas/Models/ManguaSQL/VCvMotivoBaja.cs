using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class VCvMotivoBaja
{
    public string? Nhc { get; set; }

    public int IdPaciente { get; set; }

    public string? NhcA { get; set; }

    public int? IdPacienteA { get; set; }

    public DateTime? FechaAnalitica { get; set; }

    public int? VihcvbDna { get; set; }

    public int? IdPacienteMb { get; set; }

    public DateTime? FechaBaja { get; set; }

    public int? MotivoBaja { get; set; }

    public string? NomMotivoBaja { get; set; }
}

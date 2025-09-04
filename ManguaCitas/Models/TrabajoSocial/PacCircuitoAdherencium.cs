using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacCircuitoAdherencium
{
    public int IdCircuito { get; set; }

    public int IdPaciente { get; set; }

    public string Nhc { get; set; } = null!;

    public int Status { get; set; }

    public int Año { get; set; }

    public int Periodo { get; set; }

    public int Grupo { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string Usuario { get; set; } = null!;

    public DateTime? FechaMod { get; set; }
}

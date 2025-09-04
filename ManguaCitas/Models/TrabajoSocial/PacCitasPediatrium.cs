using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacCitasPediatrium
{
    public int IdCita { get; set; }

    public int IdPac { get; set; }

    public string Nhc { get; set; } = null!;

    public string FechaVisita { get; set; } = null!;

    public string FechaProximaVisita { get; set; } = null!;

    public int IdHorario { get; set; }

    public int Usuario { get; set; }
}

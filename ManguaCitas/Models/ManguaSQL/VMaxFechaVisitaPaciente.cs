using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class VMaxFechaVisitaPaciente
{
    public DateTime? FechaVisita { get; set; }

    public int? IdPaciente { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class VMaxFechaBajaMotivoBaja
{
    public DateTime? FechaBaja { get; set; }

    public int? IdPaciente { get; set; }

    public int? MotivoBaja { get; set; }
}

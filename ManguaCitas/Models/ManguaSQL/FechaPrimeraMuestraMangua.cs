using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class FechaPrimeraMuestraMangua
{
    public int IdFechaPrimeraMuestra { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaPrimeraMuestra { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XriParametro
{
    public int IdParametros { get; set; }

    public int? IdPaciente { get; set; }

    public string? Parameter { get; set; }

    public DateTime? FechaIn { get; set; }

    public DateTime? FechaFin { get; set; }
}

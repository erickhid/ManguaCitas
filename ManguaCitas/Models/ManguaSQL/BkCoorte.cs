using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class BkCoorte
{
    public int IdBkcoorte { get; set; }

    public int? IdPaciente { get; set; }

    public string? Nhc { get; set; }

    public string? Medico { get; set; }

    public DateTime? FechaBk { get; set; }

    public string? MedicoNuevo { get; set; }

    public string? ColorMedicoNuevo { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacPacienteMedico
{
    public int IdPacMed { get; set; }

    public int? IdPaciente { get; set; }

    public string? Nhc { get; set; }

    public int? IdMedico { get; set; }

    public string? UsuarioMedico { get; set; }

    public int? UsuarioCrea { get; set; }

    public DateTime? FechaCrea { get; set; }

    public int? UsuarioModifica { get; set; }

    public DateTime? FechaModifica { get; set; }
}

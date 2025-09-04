using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacCitaslaboratorio
{
    public int IdCitaLaboratorio { get; set; }

    public string? Nhc { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaCita { get; set; }

    public int? IdHorario { get; set; }

    public int? Clinica { get; set; }

    public string? TipoCita { get; set; }

    public DateTime? FechaCrea { get; set; }

    public string? UsuarioCrea { get; set; }

    public DateTime? FechaModifica { get; set; }

    public string? UsuarioModifica { get; set; }

    public int? IdCia { get; set; }

    public string? AsistioPaciente { get; set; }

    public string? UsuarioMarcaAsistencia { get; set; }

    public DateTime? FechaAsistencia { get; set; }

    public string? OrigneCia { get; set; }
}

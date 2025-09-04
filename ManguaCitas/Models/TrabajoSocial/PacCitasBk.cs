using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacCitasBk
{
    public int IdCitas { get; set; }

    public DateTime Fecha { get; set; }

    public int IdSignosVitales { get; set; }

    public int IdPaciente { get; set; }

    public DateTime FechaProximaVisita { get; set; }

    public int Jornada { get; set; }

    public int Clinica { get; set; }

    public string Usuario { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public int? IdHorario { get; set; }

    public int? TipoVisita { get; set; }

    public string? MedicoAsignado { get; set; }

    public string? UsuarioModifica { get; set; }

    public string? HorarioEspecial { get; set; }

    public string? NuevosHorarios { get; set; }

    public string? TipoCita { get; set; }

    public int? IdCia { get; set; }

    public string? OrigneCia { get; set; }
}

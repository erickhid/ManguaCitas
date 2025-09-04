using ManguaCitas.Models.TrabajoSocial;
using System.ComponentModel.DataAnnotations;

namespace ManguaCitas.Models.TablasGeneradas
{
    public class CitaGeneral
    {
        [Key]
        public int IdCitaGeneral { get; set; }
        public DateTime? Fecha { get; set; }
        public int? IdPaciente { get; set; }
        public DateTime? FechaProximaVisita { get; set; }
        public int? Jornada { get; set; }
        public int? Clinica { get; set; }
        public int? IdHorario { get; set; }
        public int? TipoVisita { get; set; }
        public string? TipoCita { get; set; }
        public int? IdCia { get; set; }
        public string? OrigenCia { get; set; }
        public int? IdMedico { get; set; }
        public int? IdEspecialidad { get; set; }
        public string? Estado { get; set; }
        public string? UsuarioCrea { get; set; }
        public DateTime? FechaCrea { get; set; }

        // Relaciones
        public Medico? Medico { get; set; }
        public Especialidad? Especialidad { get; set; }
        public HorariosJornadaCita? Horario { get; set; }
    }

}

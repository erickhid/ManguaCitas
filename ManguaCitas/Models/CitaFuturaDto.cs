namespace ManguaCitas.Models
{
    public class CitaFuturaDto
    {
        public DateTime? FechaProximaCita { get; set; }
        public TimeSpan? HoraIni { get; set; }
        public TimeSpan? HoraFn { get; set; }
        public int? IdHorario { get; set; }
        public int? IdCitaGeneral { get; set; }
        public string? TipoCita { get; set; }
        public string? NombreEspecialidad { get; set; }
        public string? NombreMedico { get; set; }   
    }

}

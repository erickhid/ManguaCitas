namespace ManguaCitas.Models
{
    public class HorarioDisponibleDto
    {
        public DateTime? Fecha { get; set; }
        public int? IdHorario { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFin { get; set; }
        public string? Estado { get; set; } // Disponible, Ocupado, No disponible
    }
}

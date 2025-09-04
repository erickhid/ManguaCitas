namespace ManguaCitas.ViewModels
{
    public class BloqueoSubBloqueViewModel
    {
        public int IdBloqueo { get; set; }
        public DateTime? Fecha { get; set; }
        public int? IdHorario { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFin { get; set; }
        public string? Motivo { get; set; }
        public string? UsuarioCrea { get; set; }
        public DateTime? FechaCrea { get; set; }
        public string? Hora { get; set; }

    }

}

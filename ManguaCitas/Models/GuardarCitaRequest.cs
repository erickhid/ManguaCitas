namespace ManguaCitas.Models
{
    public class GuardarCitaRequest
    {
        public int? IdCita { get; set; } 
        public string? NHC { get; set; }
        public int? IdMedico { get; set; }
        public DateTime? Fecha { get; set; }
        public int? IdHorario { get; set; }
        public string? UsuarioRegistro { get; set; } 
        public int? IdEspecialidad { get; set; } 
        public string? MotivoCambio { get; set; }
        public int? IdMotivoCambio { get; set; }
    }
}

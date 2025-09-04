namespace ManguaCitas.Models
{
    public class DiasHabilesRequest
    {
        public string FechaBase { get; set; }
        public int DiasAntes { get; set; }
        public int DiasDespues { get; set; }
        public string FechaReferencia { get; set; }
        public int? IdMedico { get; set; }
        public int MaxDiasCalendario { get; set; }
    }
}

namespace ManguaCitas.ViewModels
{
    public class CohorteMedicoViewModel
    {
        public int IdMedico { get; set; }
        public string? NombreMedico { get; set; }
        public int TotalPacientes { get; set; }
        public string? Tipo { get; set; } // Actual o Disponible
    }
}

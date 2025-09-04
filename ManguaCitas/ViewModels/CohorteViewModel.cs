namespace ManguaCitas.ViewModels
{
    public class CohorteViewModel
    {
        public PacienteViewModel? Paciente { get; set; }
        public MedicoViewModel? MedicoActual { get; set; }
        public List<CohorteMedicoViewModel> CohorteMedicoViewModel { get; set; } = new List<CohorteMedicoViewModel>();
    }
}

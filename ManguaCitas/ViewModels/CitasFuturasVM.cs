using ManguaCitas.Models;

namespace ManguaCitas.ViewModels
{
    // ViewModels/CitasFuturasVM.cs
    public class CitasFuturasVM
    {
        public string NHC { get; set; } = "";
        public PacientesTSDto? PacienteTS { get; set; }
        public Dictionary<DateTime, List<CitaFuturaDto>> GruposPorFecha { get; set; } = new();
    }

}

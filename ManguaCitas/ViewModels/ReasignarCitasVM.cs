using System.ComponentModel.DataAnnotations;

namespace ManguaCitas.ViewModels
{
    public class ReasignarCitasVm
    {
        [Required]
        public int IdEspecialidad { get; set; }
        [Required]
        public int IdMedicoOrigen { get; set; }
        [Required]
        public int IdMedicoDestino { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }
        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }
        [StringLength(200)]
        public string MotivoCambio { get; set; } = "";
    }

}

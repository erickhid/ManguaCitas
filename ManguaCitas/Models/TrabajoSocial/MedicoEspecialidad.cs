using ManguaCitas.Models.TablasGeneradas;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManguaCitas.Models.TrabajoSocial
{
    [Table("MedicosEspecialidades")]
    public class MedicoEspecialidad
    {
        [Key]
        public int IdMedicoEspecialidad { get; set; }

        [Required]
        public int IdMedico { get; set; }

        [Required]
        public int IdEspecialidad { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime? FechaAsignacion { get; set; }

        [StringLength(50)]
        public string? UsuarioCrea { get; set; }

        // Relaciones (opcional para mostrar en la vista)
        [ForeignKey("IdMedico")]
        public Medico? Medico { get; set; }

        [ForeignKey("IdEspecialidad")]
        public Especialidad? Especialidad { get; set; }
    }
}

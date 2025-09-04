using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManguaCitas.Models.TrabajoSocial
{
    [Table("Especialidades")]
    public class Especialidad
    {
        [Key]
        public int IdEspecialidad { get; set; }

        [Required(ErrorMessage = "El nombre de la especialidad es obligatorio")]
        [StringLength(100)]
        public string NombreEspecialidad { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        [StringLength(10)]
        public string CodigoEspecialidad { get; set; }

        public bool Activo { get; set; } = true;

        [StringLength(50)]
        public string? UsuarioCrea { get; set; }
        
        public DateTime? FechaCrea { get; set; }
    }
}

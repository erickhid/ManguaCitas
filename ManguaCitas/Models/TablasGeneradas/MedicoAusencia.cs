using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManguaCitas.Models.TablasGeneradas
{
    public class MedicoAusencia
    {
        [Key]
        public int IdAusenciaMedico { get; set; }
        public int IdMedico { get; set; }
        public string? TipoAusencia { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string? Descripcion { get; set; }
        public string? Estado { get; set; }
        [StringLength(50)]
        [Unicode(false)]
        public string? UsuarioCrea { get; set; }
        //[Column(TypeName = "datetime")]
        //public DateTime FechaCrea { get; set; }


        // Relación con el modelo Medico (si tienes este modelo)
        public virtual Medico? Medico { get; set; }
    }
}

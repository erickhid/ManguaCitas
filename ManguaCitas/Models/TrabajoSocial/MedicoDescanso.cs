using ManguaCitas.Models.TablasGeneradas;
using ManguaCitas.Models.TrabajoSocial;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManguaCitas.Models.TrabajoSocial
{
    public class MedicoDescanso
    {
        [Key, Column(Order = 0)]
        public int IdMedico { get; set; }

        [Key, Column(Order = 1)]
        public int IdBloqueH { get; set; } // SIN atributo [Column]

        public virtual Medico? Medico { get; set; }

        [ForeignKey("IdBloqueH")]
        public virtual HorariosJornadaCita? Horario { get; set; }
    }

}

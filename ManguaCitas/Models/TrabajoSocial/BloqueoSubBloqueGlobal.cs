using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManguaCitas.Models.TrabajoSocial
{
    public class BloqueoSubBloqueGlobal
    {
        public int IdBloqueo { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime? Fecha { get; set; }

        public int? IdHorario { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan? HoraInicio { get; set; }
        [DataType(DataType.Time)]
        public TimeSpan? HoraFin { get; set; }

        [MaxLength(250)]
        public string? Motivo { get; set; }

        public string? UsuarioCrea { get; set; }
        public DateTime? FechaCrea { get; set; }

    }
}

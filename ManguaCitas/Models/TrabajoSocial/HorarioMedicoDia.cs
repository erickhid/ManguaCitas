using System;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Models.TrabajoSocial
{
    [Keyless]
    public class HorarioMedicoDia
    {
        public int Id_Bloque_H { get; set; }
        public TimeSpan? HoraIni { get; set; }
        public TimeSpan? HoraFn { get; set; }
        public int? IdMedico { get; set; }
        public string? Medico { get; set; }
        public string? Estado { get; set; }
    }
}

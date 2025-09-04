using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacCondicionesviviendum
{
    public int IdCondicionesVivienda { get; set; }

    public int IdBasalesTs { get; set; }

    public DateTime Fecha { get; set; }

    public int? NumAmbientes { get; set; }

    public string? Usuario { get; set; }

    public DateTime? FechaModificacion { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacCondicionesTipoviviendum
{
    public int IdCondicionesTipoVivienda { get; set; }

    public int IdBasalesTs { get; set; }

    public int IdCondicionesVivienda { get; set; }

    public DateTime Fecha { get; set; }

    public int TipoVivienda { get; set; }

    public string? Usuario { get; set; }
}

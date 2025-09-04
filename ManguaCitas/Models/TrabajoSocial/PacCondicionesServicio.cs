using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacCondicionesServicio
{
    public int IdCondicionesServicios { get; set; }

    public int IdBasalesTs { get; set; }

    public int IdCondicionesVivienda { get; set; }

    public DateTime Fecha { get; set; }

    public int Servicios { get; set; }

    public string? Usuario { get; set; }
}

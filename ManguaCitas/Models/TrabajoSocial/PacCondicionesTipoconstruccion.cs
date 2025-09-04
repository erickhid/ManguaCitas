using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacCondicionesTipoconstruccion
{
    public int IdCondicionesTipoConstruccion { get; set; }

    public int IdBasalesTs { get; set; }

    public int IdCondicionesVivienda { get; set; }

    public DateTime Fecha { get; set; }

    public int TipoConstruccion { get; set; }

    public string? Usuario { get; set; }
}

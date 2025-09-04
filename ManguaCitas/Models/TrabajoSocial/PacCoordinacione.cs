using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacCoordinacione
{
    public int IdCoordinacion { get; set; }

    public string TipoCoordinacion { get; set; } = null!;

    public string NomCoordinacion { get; set; } = null!;

    public string DescripcionCoordinacion { get; set; } = null!;
}

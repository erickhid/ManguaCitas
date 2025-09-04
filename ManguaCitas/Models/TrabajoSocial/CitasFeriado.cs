using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class CitasFeriado
{
    public int IdFeriados { get; set; }

    public int DiaFeriado { get; set; }

    public int MesFeriado { get; set; }

    public string Descripcion { get; set; } = null!;
}

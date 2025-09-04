using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class DatosPrueba
{
    public int IdPaciente { get; set; }

    public string Fecha { get; set; } = null!;
}

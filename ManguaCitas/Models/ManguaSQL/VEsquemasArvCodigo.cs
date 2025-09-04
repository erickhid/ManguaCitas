using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class VEsquemasArvCodigo
{
    public int? IdPaciente { get; set; }

    public DateTime? Fecha { get; set; }

    public int? EsqCodigo { get; set; }

    public int? EsqTipo { get; set; }
}

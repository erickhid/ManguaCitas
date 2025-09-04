using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XLog
{
    public int IdLog { get; set; }

    public int IdUsuario { get; set; }

    public int? IdPaciente { get; set; }

    public string? Tabla { get; set; }

    public int? Id { get; set; }

    public DateTime Fecha { get; set; }

    public string Accion { get; set; } = null!;

    public DateTime? FechaFormulario { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class LogSy
{
    public string Usuario { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string Tabla { get; set; } = null!;

    public string Campo { get; set; } = null!;

    public string? ValorAnterior { get; set; }

    public string? ValorNuevo { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XrProcedimiento
{
    public int IdProcedimientos { get; set; }

    public int? Orden { get; set; }

    public int? TypoProc { get; set; }

    public string? Descripcion { get; set; }

    public string? Procedimiento { get; set; }

    public byte? Visible { get; set; }

    public byte? Acceso { get; set; }
}

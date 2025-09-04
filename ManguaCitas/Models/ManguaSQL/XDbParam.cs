using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XDbParam
{
    public int Id { get; set; }

    public string Identificador { get; set; } = null!;

    public string? Texto { get; set; }

    public int? Valor { get; set; }

    public DateTime? FechaModificacion { get; set; }
}

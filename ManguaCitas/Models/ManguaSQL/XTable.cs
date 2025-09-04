using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XTable
{
    public string TableName { get; set; } = null!;

    public int TableType { get; set; }

    public int? ImportOrder { get; set; }

    public string? ImportFields { get; set; }

    public string? YId { get; set; }

    public string? YFid { get; set; }

    public string? VbaClass { get; set; }

    public string? CampoFecha { get; set; }

    public string? PantallaNombre { get; set; }

    public int? PantallaOrden { get; set; }
}

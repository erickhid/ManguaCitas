using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class CcMErrListum
{
    public int IdErr { get; set; }

    public string ErrCode { get; set; } = null!;

    public string? Descripcion { get; set; }

    public byte? Inactivo { get; set; }
}

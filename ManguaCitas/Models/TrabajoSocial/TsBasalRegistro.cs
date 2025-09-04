using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class TsBasalRegistro
{
    public int IdTsregistros { get; set; }

    public int IdBasalesTs { get; set; }

    public int IdSTb { get; set; }

    public int IdOp { get; set; }

    public string? TipoCampo { get; set; }

    public string? Descripcion { get; set; }

    public string? Descripcion2 { get; set; }
}

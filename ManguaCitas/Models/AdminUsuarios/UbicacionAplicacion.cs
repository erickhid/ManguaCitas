using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.AdminUsuarios;

public partial class UbicacionAplicacion
{
    public int IdUbicacion { get; set; }

    public string? NombreUbicacion { get; set; }

    public string? VersionAplicacion { get; set; }

    public int? CodigoAplicacion { get; set; }
}

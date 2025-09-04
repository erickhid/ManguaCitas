using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.AdminUsuarios;

public partial class Unidad
{
    public int IdUnidad { get; set; }

    public string NomUnidad { get; set; } = null!;

    public string? AtiendePacientes { get; set; }
}

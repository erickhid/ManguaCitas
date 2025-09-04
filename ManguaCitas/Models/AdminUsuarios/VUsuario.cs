using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.AdminUsuarios;

public partial class VUsuario
{
    public int Id { get; set; }

    public int IdUsuario { get; set; }

    public string NomUsuario { get; set; } = null!;

    public string? NombreCompleto { get; set; }

    public string Bdname { get; set; } = null!;

    public string NomUnidad { get; set; } = null!;

    public string NomPerfil { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string? EsDoctor { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.AdminUsuarios;

public partial class Usuario
{
    public int Id { get; set; }

    public int IdUsuario { get; set; }

    public string NomUsuario { get; set; } = null!;

    public int IdBdacceso { get; set; }

    public int IdUnidad { get; set; }

    public int IdPerfil { get; set; }

    public int Edicion { get; set; }

    public string Estatus { get; set; } = null!;

    public DateOnly Fecha { get; set; }

    public string? NombreCompleto { get; set; }

    public string? EsDoctor { get; set; }
}

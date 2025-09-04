using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento perfiles / roles
/// </summary>
public partial class UsuarioPerfil
{
    public int IdPerfil { get; set; }

    public string? NomPerfil { get; set; }

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}

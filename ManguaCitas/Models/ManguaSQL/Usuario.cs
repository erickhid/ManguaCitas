using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos Usuario (nombre, pwd y rol)
/// </summary>
public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string? NomUsuario { get; set; }

    public int? Perfil { get; set; }

    public int? Procedencia { get; set; }

    public string? Clave { get; set; }

    public byte Eliminar { get; set; }

    public byte Modificar { get; set; }

    public string? NombreCompleto { get; set; }

    public string? EsDoctor { get; set; }

    public virtual UsuarioPerfil? PerfilNavigation { get; set; }

    public virtual PacMProcedencium? ProcedenciaNavigation { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos de la persona de contacto del paciente
/// </summary>
public partial class PacPersonacontacto
{
    public int IdPaciente { get; set; }

    public string? NombreApellidos { get; set; }

    public string? Relacion { get; set; }

    public string? Telefono { get; set; }

    public string? Domicilio { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string? OtrosContactos { get; set; }

    public virtual PacId IdPacienteNavigation { get; set; } = null!;
}

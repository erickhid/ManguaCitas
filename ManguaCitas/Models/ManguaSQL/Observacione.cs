using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos Observaciones generales (del paciente)
/// </summary>
public partial class Observacione
{
    public int IdObservaciones { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaObservaciones { get; set; }

    public string? Observaciones { get; set; }

    public string? Persona { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }
}

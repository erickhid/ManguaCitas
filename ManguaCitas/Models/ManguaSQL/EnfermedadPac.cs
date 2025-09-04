using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos de las enfermedades del paciente
/// </summary>
public partial class EnfermedadPac
{
    public int IdEnfermedadPaciente { get; set; }

    public int? IdPaciente { get; set; }

    /// <summary>
    /// 1:Definitoria, 2:Relacionada, 3:General
    /// </summary>
    public int? TipoEnfermedad { get; set; }

    public string? Enfermedad { get; set; }

    public DateTime? FechaEnfermedad { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string? NomEnfermedad { get; set; }

    /// <summary>
    /// Si, No, NC, Missing
    /// </summary>
    public int? Tratada { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos Baja del paciente
/// </summary>
public partial class PacBaja
{
    public int IdBaja { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaBaja { get; set; }

    public int? MotivoBaja { get; set; }

    public string? MotivoMuerte { get; set; }

    public int? MotivoRelacionadoVih { get; set; }

    public string? Comentarios { get; set; }

    /// <summary>
    /// La fecha 01/01/1700 se utiliza como fecha nula
    /// </summary>
    public DateTime? FechaReactivacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Paciente traslado a otro UAI [M_HOSPITAL]
    /// </summary>
    public int? TrasladoA { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual PacMMotivobaja? MotivoBajaNavigation { get; set; }

    public virtual MSinonc? MotivoRelacionadoVihNavigation { get; set; }

    public virtual MHospital? TrasladoANavigation { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos vacunas paciente
/// </summary>
public partial class TratamientoVacuna
{
    public int IdTratamientoVacuna { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaVacuna { get; set; }

    public int? Vacuna { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Campo calculado que nos dice si tiene Efectos Secundarios
    /// </summary>
    public bool TieneEs { get; set; }

    /// <summary>
    /// Nou Nov08
    /// </summary>
    public int? TipoDosis { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual TtmMTipodosi? TipoDosisNavigation { get; set; }

    public virtual TtmMVacuna? VacunaNavigation { get; set; }
}

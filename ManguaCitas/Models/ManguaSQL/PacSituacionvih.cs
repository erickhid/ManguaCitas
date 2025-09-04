using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos situación VIH del paciente
/// </summary>
public partial class PacSituacionvih
{
    public int IdPaciente { get; set; }

    public DateTime? FechaSituacionVih { get; set; }

    public int? GrupoTransmision { get; set; }

    public DateTime? FechaVih { get; set; }

    /// <summary>
    /// nou
    /// </summary>
    public int? TipoCentro { get; set; }

    /// <summary>
    /// nou
    /// </summary>
    public string? OtroTipoCentro { get; set; }

    public int? LugarVih { get; set; }

    public int? RazonTest { get; set; }

    public int? TestVihprevio { get; set; }

    public DateTime? FechaUltimoVihneg { get; set; }

    public int? ControlVihiniciadoAqui { get; set; }

    public int? TratamientoArvprevio { get; set; }

    public DateTime? FechaOrientacion { get; set; }

    public int? LugarOrientacion { get; set; }

    public int? AnyoProbableInfeccion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacId IdPacienteNavigation { get; set; } = null!;
}

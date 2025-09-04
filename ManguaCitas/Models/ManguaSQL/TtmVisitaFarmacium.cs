using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Ficha de farmacia
/// </summary>
public partial class TtmVisitaFarmacium
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdVisitaFarmacia { get; set; }

    /// <summary>
    /// Identificador de paciente
    /// </summary>
    public int IdPaciente { get; set; }

    /// <summary>
    /// Fecha de toma
    /// </summary>
    public DateTime Fecha1 { get; set; }

    /// <summary>
    /// Cantidad de dias
    /// </summary>
    public int? Cdias { get; set; }

    /// <summary>
    /// Fecha de devuelta
    /// </summary>
    public DateTime? Fecha2 { get; set; }

    /// <summary>
    /// Adherencia
    /// </summary>
    public double? Adherencia { get; set; }

    /// <summary>
    /// Fecha de modificación
    /// </summary>
    public DateTime? FechaModificacion { get; set; }

    public virtual PacId IdPacienteNavigation { get; set; } = null!;

    public virtual ICollection<TtmVisitaFarmaciaMedR> TtmVisitaFarmaciaMedRs { get; set; } = new List<TtmVisitaFarmaciaMedR>();

    public virtual ICollection<TtmVisitaFarmaciaMed> TtmVisitaFarmaciaMeds { get; set; } = new List<TtmVisitaFarmaciaMed>();
}

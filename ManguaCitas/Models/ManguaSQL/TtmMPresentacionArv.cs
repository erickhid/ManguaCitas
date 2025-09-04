using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Categorías para TTM_VISITA_FARMACIA_MED.PresentacionARV
/// </summary>
public partial class TtmMPresentacionArv
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdPresentacionArv { get; set; }

    /// <summary>
    /// Nombre de presentación
    /// </summary>
    public string NomPresentacionArv { get; set; } = null!;

    public virtual ICollection<TtmVisitaFarmaciaMedR> TtmVisitaFarmaciaMedRs { get; set; } = new List<TtmVisitaFarmaciaMedR>();

    public virtual ICollection<TtmVisitaFarmaciaMed> TtmVisitaFarmaciaMeds { get; set; } = new List<TtmVisitaFarmaciaMed>();
}

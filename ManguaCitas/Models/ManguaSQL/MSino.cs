using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Si = 1/No = 2)
/// </summary>
public partial class MSino
{
    public int IdSiNo { get; set; }

    public string? NomSiNo { get; set; }

    public virtual ICollection<PacInterconsultum> PacInterconsulta { get; set; } = new List<PacInterconsultum>();

    public virtual ICollection<PacSociodemog> PacSociodemogs { get; set; } = new List<PacSociodemog>();

    public virtual ICollection<TtmVisitaFarmaciaMedR> TtmVisitaFarmaciaMedRs { get; set; } = new List<TtmVisitaFarmaciaMedR>();

    public virtual ICollection<TtmVisitaFarmaciaMed> TtmVisitaFarmaciaMeds { get; set; } = new List<TtmVisitaFarmaciaMed>();
}

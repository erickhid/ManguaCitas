using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos de los efectos secundarios de ttm con ARV
/// </summary>
public partial class TtmEfectossecundario
{
    public int IdEfectoSecundarioTtm { get; set; }

    public int? IdTratamiento { get; set; }

    public DateTime? FechaEfectoSecundario { get; set; }

    public int? EfectoSecundario { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string? OtroEfectoSecundario { get; set; }

    /// <summary>
    /// Nou camp Nov08. Possibles valors ARV, PRO,OTR, VAC
    /// </summary>
    public string? TipoTtm { get; set; }

    public virtual TtmMEfectosecundario? EfectoSecundarioNavigation { get; set; }
}

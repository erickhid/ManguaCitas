using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Medicamentos de ficha de farmacia
/// </summary>
public partial class TtmVisitaFarmaciaMedR
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdVisitaFarmaciaMed { get; set; }

    /// <summary>
    /// Identificador de la tabla TTM_VISITA_FARMACIA
    /// </summary>
    public int IdVisitaFarmacia { get; set; }

    /// <summary>
    /// Identificador de medicamento
    /// </summary>
    public int IdMed { get; set; }

    /// <summary>
    /// Presentacion
    /// </summary>
    public int PresentacionArv { get; set; }

    /// <summary>
    /// Frequencia
    /// </summary>
    public int Frecuencia { get; set; }

    /// <summary>
    /// Cantidad de dosis
    /// </summary>
    public int Cdosis { get; set; }

    /// <summary>
    /// Dosis devueltan
    /// </summary>
    public int? Devuelto { get; set; }

    /// <summary>
    /// Observaciones en texto
    /// </summary>
    public string? Observaciones { get; set; }

    /// <summary>
    /// Desabastecimiento
    /// </summary>
    public int? Desabastecimiento { get; set; }

    /// <summary>
    /// Fecha de modificación
    /// </summary>
    public DateTime? FechaModificacion { get; set; }

    public virtual MSino? DesabastecimientoNavigation { get; set; }

    public virtual TtmMFrecuencium FrecuenciaNavigation { get; set; } = null!;

    public virtual TtmMProfilaxis IdMedNavigation { get; set; } = null!;

    public virtual TtmVisitaFarmacium IdVisitaFarmaciaNavigation { get; set; } = null!;

    public virtual TtmMPresentacionArv PresentacionArvNavigation { get; set; } = null!;
}

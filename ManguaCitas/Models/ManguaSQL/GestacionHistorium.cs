using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos de historia de gestacion. Datos basales para mujeres.
/// </summary>
public partial class GestacionHistorium
{
    /// <summary>
    /// Identificador del paciente, tabla [PAC_ID]
    /// </summary>
    public int IdPaciente { get; set; }

    public DateTime? FechaHistoriaGestacion { get; set; }

    /// <summary>
    /// Número de gestaciones a término
    /// </summary>
    public int? NumGestacionesTermino { get; set; }

    /// <summary>
    /// Número de prematuros
    /// </summary>
    public int? NumPrematuros { get; set; }

    /// <summary>
    /// Número de abortos
    /// </summary>
    public int? NumAbortos { get; set; }

    /// <summary>
    /// Número de recién nacidos vivos
    /// </summary>
    public int? NumNacidosVivos { get; set; }

    /// <summary>
    /// Número de productos de concepción
    /// </summary>
    public int? NumProductosCocepcion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacId IdPacienteNavigation { get; set; } = null!;
}

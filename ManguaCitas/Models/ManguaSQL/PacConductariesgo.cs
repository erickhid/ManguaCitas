using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos Conducta de Riesgo del paciente
/// </summary>
public partial class PacConductariesgo
{
    public int IdConducta { get; set; }

    public int? IdPaciente { get; set; }

    /// <summary>
    /// Nou camp relacionat amb PAC_M_GRUPOVULNERABILIDAD Set08
    /// </summary>
    public int? GrupoVulnerabilidad { get; set; }

    public int? Udvp { get; set; }

    /// <summary>
    /// Nou camp set08
    /// </summary>
    public int? Udvpprevio { get; set; }

    public int? ComparteJeringas { get; set; }

    public DateTime? FechaUltimaCompartida { get; set; }

    public int? Tabaco { get; set; }

    public int? ConsumoTabaco { get; set; }

    public int? Alcohol { get; set; }

    /// <summary>
    /// Abans era un num
    /// </summary>
    public string? ConsumoAlcohol { get; set; }

    public int? Prision { get; set; }

    public int? PrivadoLibertad { get; set; }

    public DateTime? FechaEntrada { get; set; }

    public DateTime? FechaSalida { get; set; }

    public DateTime? FechaConductaRiesgo { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual ICollection<PacDroga> PacDrogas { get; set; } = new List<PacDroga>();
}

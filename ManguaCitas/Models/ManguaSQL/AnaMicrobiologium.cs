using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos analíticas de Microbiología
/// </summary>
public partial class AnaMicrobiologium
{
    public int IdAnaliticaMicro { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaCultivo { get; set; }

    public int? Procedimiento { get; set; }

    /// <summary>
    /// nou camp
    /// </summary>
    public string? OtroTipoMuestra { get; set; }

    public int? TipoMicroorganismo { get; set; }

    public int? Microorganismo { get; set; }

    /// <summary>
    /// nou camp
    /// </summary>
    public int? Colonias { get; set; }

    public int? Resultado { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }
}

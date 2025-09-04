using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class PacRelacion
{
    /// <summary>
    /// Id de tabla PAC_RELACION
    /// </summary>
    public int IdRelacion { get; set; }

    /// <summary>
    /// Identificador del paciente A
    /// </summary>
    public int IdPacienteA { get; set; }

    /// <summary>
    /// Identificador del paciente B
    /// </summary>
    public int? IdPacienteB { get; set; }

    public int? IdPersonaExt { get; set; }

    public int? IdGestacion { get; set; }

    /// <summary>
    /// Tipo de relacion. Tabla PAC_RELACION_M
    /// </summary>
    public int TipoRelacion { get; set; }

    /// <summary>
    /// Fecha y tiempo de modificacion
    /// </summary>
    public DateTime? FechaModificacion { get; set; }

    public virtual PacId IdPacienteANavigation { get; set; } = null!;

    public virtual PacId? IdPacienteBNavigation { get; set; }

    public virtual PacRelacionMTipo TipoRelacionNavigation { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Código TAR.
/// </summary>
public partial class TratamientoArvCodigo
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdTratamientoArvCodigo { get; set; }

    /// <summary>
    /// Identificador del paciente
    /// </summary>
    public int IdPaciente { get; set; }

    /// <summary>
    /// Fecha de cambio de código TAR
    /// </summary>
    public DateTime FechaCodigoTar { get; set; }

    /// <summary>
    /// Código TAR
    /// </summary>
    public string CodigoTar { get; set; } = null!;

    /// <summary>
    /// Fecha y hora de modificación
    /// </summary>
    public DateTime FechaModificacion { get; set; }

    public virtual PacId IdPacienteNavigation { get; set; } = null!;
}

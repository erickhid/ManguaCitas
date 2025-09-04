using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos de consumo alcohol o drogas durante gestacion
/// </summary>
public partial class GestacionAlcDroga
{
    /// <summary>
    /// Identificador de tabla [GESTACION_ALC_DROGA]
    /// </summary>
    public int IdGestacionAlcDroga { get; set; }

    /// <summary>
    /// Identificfdor de tabla [GESTACION]
    /// </summary>
    public int IdGestacion { get; set; }

    /// <summary>
    /// Tipo de Droga, tabla [PAC_M_DROGA]
    /// </summary>
    public int? IdDroga { get; set; }

    /// <summary>
    /// Alcohol o no (1/0)
    /// </summary>
    public byte Alcohol { get; set; }

    /// <summary>
    /// Semana de inicio de consumo
    /// </summary>
    public int? SemanaInicio { get; set; }

    /// <summary>
    /// Semana de fin de consumo
    /// </summary>
    public int? SemanaFin { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacMDroga? IdDrogaNavigation { get; set; }

    public virtual Gestacion IdGestacionNavigation { get; set; } = null!;
}

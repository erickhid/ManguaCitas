using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Metodos addicionales de planificación familiar
/// </summary>
public partial class SignosvitalesPlanificacion
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdSignosvitalesPlanificacion { get; set; }

    /// <summary>
    /// Identificador de visita
    /// </summary>
    public int IdSignosVitales { get; set; }

    /// <summary>
    /// Identificador del metodo de palnificación familiar
    /// </summary>
    public int IdMetodoPlanificacion { get; set; }

    public virtual MMetodoPlanificacion IdMetodoPlanificacionNavigation { get; set; } = null!;

    public virtual Signosvitale IdSignosVitalesNavigation { get; set; } = null!;
}

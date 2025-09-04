using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Metodo de planificación familiar
/// </summary>
public partial class MMetodoPlanificacion
{
    /// <summary>
    /// Identificador de la tabla
    /// </summary>
    public int IdMetodoPlanificacion { get; set; }

    /// <summary>
    /// Nombre del metodo de planificación familiar
    /// </summary>
    public string NomMetodoPlanificacion { get; set; } = null!;

    public virtual ICollection<SignosvitalesPlanificacion> SignosvitalesPlanificacions { get; set; } = new List<SignosvitalesPlanificacion>();
}

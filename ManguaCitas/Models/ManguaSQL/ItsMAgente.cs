using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento agentes de ITSs
/// </summary>
public partial class ItsMAgente
{
    public int IdAgenteIts { get; set; }

    public string? NomAgenteIts { get; set; }

    public virtual ICollection<It> Its { get; set; } = new List<It>();
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Síndromes ITSs
/// </summary>
public partial class ItsMSindrome
{
    public int IdSindromeIts { get; set; }

    public string? NomSindromeIts { get; set; }

    public virtual ICollection<It> Its { get; set; } = new List<It>();
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Papanicolau (utilizado en signos vitales)
/// </summary>
public partial class SignosvitMPapanicolau
{
    public int IdPapanicolau { get; set; }

    public string? NomPapanicolau { get; set; }

    public virtual ICollection<AnaCitologium> AnaCitologia { get; set; } = new List<AnaCitologium>();
}

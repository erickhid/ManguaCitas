using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class VListaPacientesEsquema
{
    public string? Nhc { get; set; }

    public int? Cohorte { get; set; }

    public int IdGenero { get; set; }

    public int? Edad { get; set; }

    public string? FechaBaja { get; set; }

    public string? NomMotivoBaja { get; set; }

    public int? Esqid1 { get; set; }

    public int? Esqid2 { get; set; }

    public int? Esqid3 { get; set; }

    public int? Esqid4 { get; set; }

    public int? Esqid5 { get; set; }

    public int? Esqid6 { get; set; }
}

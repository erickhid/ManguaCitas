using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class VConsultaPaciente
{
    public string? Nhc { get; set; }

    public string? Cohorte { get; set; }

    public string? Género { get; set; }

    public int? Edad { get; set; }

    public string? FechaAnalitica { get; set; }

    public int? AnaliticaAño { get; set; }

    public int? AnaliticaMes { get; set; }

    public double? Cd4 { get; set; }

    public string Tmp { get; set; } = null!;

    public string Azitro { get; set; } = null!;

    public string? FechaBaja { get; set; }

    public int? FechaBajaAño { get; set; }

    public int? FechaBajaMes { get; set; }

    public string? NomMotivoBaja { get; set; }

    public string? FechaVisita { get; set; }

    public int? FechaVisitaAño { get; set; }

    public int? FechaVisitaMes { get; set; }

    public string? Esq1 { get; set; }

    public string? Esq2 { get; set; }

    public string? Esq3 { get; set; }

    public string? Esq4 { get; set; }

    public string? Esq5 { get; set; }

    public string? Esq6 { get; set; }
}

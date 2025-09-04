using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class ListaRebotesVirale
{
    public int Id { get; set; }

    public int IdPaciente { get; set; }

    public string? ParRebote { get; set; }

    public int? NumeroCargaViral { get; set; }

    public int? CvEvaluada { get; set; }

    public int? CvAnterior { get; set; }

    public string? TipoIncremento { get; set; }

    public DateOnly? FechaCargaViralAnterior { get; set; }

    public DateOnly? FechaCargaViral { get; set; }
}

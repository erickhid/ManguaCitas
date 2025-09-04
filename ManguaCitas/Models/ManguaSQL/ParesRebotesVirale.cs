using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class ParesRebotesVirale
{
    public int Id { get; set; }

    public int? IdPaciente { get; set; }

    public string? ParRebote { get; set; }

    public string? Nhc { get; set; }

    public int? NumeroReboteViral { get; set; }

    public int? NumeroCargaViral { get; set; }

    public int? CvEvaluada { get; set; }

    public int? CvAnterior { get; set; }

    public string? TipoIncremento { get; set; }

    public DateOnly? FechaCargaViralAnterior { get; set; }

    public DateOnly? FechaCargaViral { get; set; }

    public decimal? PromAdherenciaEnPeriodo { get; set; }

    public int? NumeroAdherencias { get; set; }

    public decimal? PromAutoAdherenciaEnPeriodo { get; set; }

    public int? NumeroAutoAdherencias { get; set; }

    public int? EvaluadoEnDias { get; set; }

    public decimal? AdherenciaMinima { get; set; }

    public decimal? AdherenciaMaxima { get; set; }
}

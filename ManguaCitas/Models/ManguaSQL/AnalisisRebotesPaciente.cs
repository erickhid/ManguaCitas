using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class AnalisisRebotesPaciente
{
    public long? Id { get; set; }

    public int? Cohorte { get; set; }

    public string? Nhc { get; set; }

    public int? Edad { get; set; }

    public string? Genero { get; set; }

    public string? EstadoCivil { get; set; }

    public string? TieneHijos { get; set; }

    public int? NumeroHijos { get; set; }

    public string? Etnia { get; set; }

    public string? OrientacionSexual { get; set; }

    public DateOnly? FechaDiagnosticoVih { get; set; }

    public string? DepartamentoResidencia { get; set; }

    public string? MunicipioResidencia { get; set; }

    public string? NivelEducativo { get; set; }

    public string? Salario { get; set; }

    public string? RelacionPareja { get; set; }

    public double? Cd4Basal { get; set; }

    public int? UltimaCargaViral { get; set; }

    public DateOnly? FechaUltimaCita { get; set; }

    public string? EsquemaEnUltimaCita { get; set; }

    public string? Alcohol { get; set; }

    public string? Tabaco { get; set; }

    public int? CvBasal { get; set; }

    public DateOnly? AnalisisCambio1 { get; set; }

    public string? DetalleCambioEsquema1 { get; set; }

    public string? FechaCambio1 { get; set; }

    public string? AnalisisCambio2 { get; set; }

    public string? DetalleCambioEsquema2 { get; set; }

    public string? FechaCambio2 { get; set; }

    public string? AnalisisCambio3 { get; set; }

    public string? DetalleCambioEsquema3 { get; set; }

    public string? FechaCambio3 { get; set; }

    public string? AnalisisCambio4 { get; set; }

    public string? DetalleCambioEsquema4 { get; set; }

    public string? FechaCambio4 { get; set; }

    public string? AnalisisCambio5 { get; set; }

    public string? DetalleCambioEsquema5 { get; set; }

    public string? FechaCambio5 { get; set; }

    public int? NumeroReboteViral { get; set; }

    public int? CvReboteViral { get; set; }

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

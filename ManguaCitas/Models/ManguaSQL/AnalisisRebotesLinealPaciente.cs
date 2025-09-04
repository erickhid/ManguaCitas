using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class AnalisisRebotesLinealPaciente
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

    public string? TipoVivienda { get; set; }

    public int? NadieNinguno { get; set; }

    public int? Padres { get; set; }

    public int? Pareja { get; set; }

    public int? Hijos { get; set; }

    public int? FamiliaMaternal { get; set; }

    public int? FamiliaPaternal { get; set; }

    public int? Hermanos { get; set; }

    public int? Amigos { get; set; }

    public int? FamiliaConyuge { get; set; }

    public int? EnContextoDeProstitucion { get; set; }

    public int? Adicciones { get; set; }

    public int? ViolenciaIntrafamiliar { get; set; }

    public int? Callejizacion { get; set; }

    public int? Desempleo { get; set; }

    public int? HogarDesintegrado { get; set; }

    public int? RepitenciaEscolar { get; set; }

    public int? Pobreza { get; set; }

    public int? ExtremaPobreza { get; set; }

    public string? ItrEstatus { get; set; }

    public short? ItrCvMenorIgual200 { get; set; }

    public DateOnly? ItrFechaInicioTratamiento { get; set; }

    public DateOnly? ItrFechaCvIndetectable { get; set; }

    public int? ItrDifItCvIndetectable { get; set; }

    public int? CvbCvMenorIgual200 { get; set; }

    public int? CvbCvBasal { get; set; }

    public DateOnly? CvbFechaCvbasalCvmin200 { get; set; }

    public DateOnly? CvbFechaCvBasal { get; set; }

    public short? CvbDiasHastaCvIndetectable { get; set; }

    public double? Cd4Basal { get; set; }

    public int? UltimaCargaViral { get; set; }

    public DateOnly? FechaUltimaCv { get; set; }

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

    public int? CvEvaluada1 { get; set; }

    public int? CvAnterior1 { get; set; }

    public string? TipoIncremento1 { get; set; }

    public DateOnly? FechaCargaViralAnterior1 { get; set; }

    public DateOnly? FechaCargaViral1 { get; set; }

    public decimal? PromAdherenciaEnPeriodo1 { get; set; }

    public decimal? PromAutoAdherenciaEnPeriodo1 { get; set; }

    public int? EvaluadoEnDias1 { get; set; }

    public decimal? AdherenciaMinima1 { get; set; }

    public decimal? AdherenciaMaxima1 { get; set; }

    public int? CvEvaluada2 { get; set; }

    public int? CvAnterior2 { get; set; }

    public string? TipoIncremento2 { get; set; }

    public DateOnly? FechaCargaViralAnterior2 { get; set; }

    public DateOnly? FechaCargaViral2 { get; set; }

    public decimal? PromAdherenciaEnPeriodo2 { get; set; }

    public decimal? PromAutoAdherenciaEnPeriodo2 { get; set; }

    public int? EvaluadoEnDias2 { get; set; }

    public decimal? AdherenciaMinima2 { get; set; }

    public decimal? AdherenciaMaxima2 { get; set; }

    public int? CvEvaluada3 { get; set; }

    public int? CvAnterior3 { get; set; }

    public string? TipoIncremento3 { get; set; }

    public DateOnly? FechaCargaViralAnterior3 { get; set; }

    public DateOnly? FechaCargaViral3 { get; set; }

    public decimal? PromAdherenciaEnPeriodo3 { get; set; }

    public decimal? PromAutoAdherenciaEnPeriodo3 { get; set; }

    public int? EvaluadoEnDias3 { get; set; }

    public decimal? AdherenciaMinima3 { get; set; }

    public decimal? AdherenciaMaxima3 { get; set; }

    public int? CvEvaluada4 { get; set; }

    public int? CvAnterior4 { get; set; }

    public string? TipoIncremento4 { get; set; }

    public DateOnly? FechaCargaViralAnterior4 { get; set; }

    public DateOnly? FechaCargaViral4 { get; set; }

    public decimal? PromAdherenciaEnPeriodo4 { get; set; }

    public decimal? PromAutoAdherenciaEnPeriodo4 { get; set; }

    public int? EvaluadoEnDias4 { get; set; }

    public decimal? AdherenciaMinima4 { get; set; }

    public decimal? AdherenciaMaxima4 { get; set; }

    public int? CvEvaluada5 { get; set; }

    public int? CvAnterior5 { get; set; }

    public string? TipoIncremento5 { get; set; }

    public DateOnly? FechaCargaViralAnterior5 { get; set; }

    public DateOnly? FechaCargaViral5 { get; set; }

    public decimal? PromAdherenciaEnPeriodo5 { get; set; }

    public decimal? PromAutoAdherenciaEnPeriodo5 { get; set; }

    public int? EvaluadoEnDias5 { get; set; }

    public decimal? AdherenciaMinima5 { get; set; }

    public decimal? AdherenciaMaxima5 { get; set; }
}

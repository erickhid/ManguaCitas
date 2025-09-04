using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class AnalisisRebotesParesPaciente
{
    public int? Cohorte { get; set; }

    public string? ParRebote { get; set; }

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

    public double? Cd4Basal { get; set; }

    public int? UltimaCargaViral { get; set; }

    public DateOnly? FechaUltimaCita { get; set; }

    public string? EsquemaEnUltimaCita { get; set; }

    public string? Alcohol { get; set; }

    public string? Tabaco { get; set; }

    public int? CvBasal { get; set; }

    public DateOnly? FechaCargaViralBasal { get; set; }

    public string? AnalisisCambio1 { get; set; }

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

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos analíticas de serología
/// </summary>
public partial class AnaSerologium
{
    public int IdAnaliticaSerologia { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaAnalitica { get; set; }

    public int? Ppd { get; set; }

    public int? Vihrapido { get; set; }

    public int? Vihelisa { get; set; }

    public int? Vihwb { get; set; }

    public int? ToxoplasmaIgM { get; set; }

    public int? ToxoplasmaIgG { get; set; }

    public int? CmvigM { get; set; }

    public int? CmvigG { get; set; }

    public int? QuantAgCmv { get; set; }

    public int? VhaigM { get; set; }

    public int? VhaigG { get; set; }

    public int? VhbagHbs { get; set; }

    public int? VhbagHbsTestRapido { get; set; }

    public int? VhbacHbsQuant { get; set; }

    public int? VhbacHbcIgM { get; set; }

    public int? VhbacHbcTotal { get; set; }

    public int? VhbagHbe { get; set; }

    public int? VhbacHbe { get; set; }

    public int? Vhbdnavhb { get; set; }

    public int? VhbacHbs { get; set; }

    public int? VhcacHcv { get; set; }

    public int? VhcacHcvconf { get; set; }

    public int? Vhcrnahcv { get; set; }

    public int? Vhcrnaquant { get; set; }

    public int? VhdacHdv { get; set; }

    public int? CriptococoAntigeno { get; set; }

    public int? SifilisVdrl { get; set; }

    public int? NivelesVdrl { get; set; }

    public int? SifilisRpr { get; set; }

    public int? NivelesRpr { get; set; }

    public int? SifilisFtaabs { get; set; }

    public int? SifilisTpha { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Camps nous
    /// </summary>
    public int? HerpesIgm { get; set; }

    public int? HerpesIgg { get; set; }

    public int? Herpes2Igg { get; set; }

    public int? Herpes2Igm { get; set; }

    public int? RubeolaIgm { get; set; }

    public int? RubeolaIgg { get; set; }

    public int? AgHistoplasma { get; set; }

    public int? Aso { get; set; }

    public int? Fr { get; set; }

    public int? Pcr { get; set; }

    public int? AcHistoplasma { get; set; }

    public int? ComplementoC4 { get; set; }

    public int? ComplementoC3 { get; set; }

    public int? PruebaEmbarazo { get; set; }

    public int? Coccidioides { get; set; }

    public int? Histoplasma { get; set; }

    public int? LeptospiraIgg { get; set; }

    public int? LeptospiraIgm { get; set; }

    public int? InfluenzaA { get; set; }

    public int? InfluenzaB { get; set; }

    public int? MicoplasmaIgg { get; set; }

    public int? MicoplasmaIgm { get; set; }

    public int? Monotest { get; set; }

    public int? Micoplasma { get; set; }

    public int? DengueIgg { get; set; }

    public int? DengueIgm { get; set; }

    public int? Dengue { get; set; }

    public int? NivelAgCriptococo { get; set; }

    /// <summary>
    /// PCR ADN proviral [M_POSITIVO_NEGATIVO_NOESPECIFICO]
    /// </summary>
    public int? VihAdnproviral { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }
}

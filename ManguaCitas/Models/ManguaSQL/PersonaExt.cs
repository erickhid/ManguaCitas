using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos de personas que no son pacientes de hospital.
/// </summary>
public partial class PersonaExt
{
    public int IdPersonaExt { get; set; }

    /// <summary>
    /// Identificador del paciente. Puede ser NULL
    /// </summary>
    public int? IdPaciente { get; set; }

    /// <summary>
    /// SDDMMAAPDDMMXXYYNN
    /// </summary>
    public string? IdMangua { get; set; }

    /// <summary>
    /// Num de Historia Clinica del paciente
    /// </summary>
    public string? Nhc { get; set; }

    /// <summary>
    /// Nos dice si el paciente es baja o no
    /// </summary>
    public bool Baja { get; set; }

    /// <summary>
    /// Primer Nombre
    /// </summary>
    public string PrimerNombre { get; set; } = null!;

    /// <summary>
    /// Segundo Nombre
    /// </summary>
    public string? SegundoNombre { get; set; }

    /// <summary>
    /// Primer Apellido.
    /// </summary>
    public string PrimerApellido { get; set; } = null!;

    /// <summary>
    /// Segundo Apellido
    /// </summary>
    public string? SegundoApellido { get; set; }

    /// <summary>
    /// Hospital de antención [M_HOSPITAL]
    /// </summary>
    public int? Hospital { get; set; }

    /// <summary>
    /// Numero Hospitalaria
    /// </summary>
    public string? NumHospitalaria { get; set; }

    /// <summary>
    /// Numero Consejeria
    /// </summary>
    public string? NumConsejeria { get; set; }

    /// <summary>
    /// Genero
    /// </summary>
    public int IdGenero { get; set; }

    /// <summary>
    /// Fecha de nacimiento
    /// </summary>
    public DateTime? FechaNacimiento { get; set; }

    /// <summary>
    /// Departamento de nacimiento
    /// </summary>
    public int? DepartamentoNacimiento { get; set; }

    /// <summary>
    /// Municipio de nacimiento
    /// </summary>
    public int? MunicipioNacimiento { get; set; }

    /// <summary>
    /// Pais de nacimiento
    /// </summary>
    public int? PaisNacimiento { get; set; }

    /// <summary>
    /// Cedula
    /// </summary>
    public string? Cedula { get; set; }

    /// <summary>
    /// Direccion
    /// </summary>
    public string? Direccion { get; set; }

    /// <summary>
    /// Telefono fijo
    /// </summary>
    public string? TelefonoFijo { get; set; }

    /// <summary>
    /// Telefono movil
    /// </summary>
    public string? TelefonoMovil { get; set; }

    /// <summary>
    /// Departamento de residencia
    /// </summary>
    public int? DepartamentoResidencia { get; set; }

    /// <summary>
    /// Municipio de residencia
    /// </summary>
    public int? MunicipioResidencia { get; set; }

    /// <summary>
    /// Pais de residencia
    /// </summary>
    public int? PaisResidencia { get; set; }

    /// <summary>
    /// Etnia
    /// </summary>
    public int? Etnia { get; set; }

    /// <summary>
    /// Religion
    /// </summary>
    public int? Religion { get; set; }

    /// <summary>
    /// Estado civil
    /// </summary>
    public int? EstadoCivil { get; set; }

    /// <summary>
    /// Numero de hijos
    /// </summary>
    public int? NumHijos { get; set; }

    /// <summary>
    /// Nivel educativo
    /// </summary>
    public int? NivelEducativo { get; set; }

    /// <summary>
    /// Situacion laboral
    /// </summary>
    public int? SituacionLaboral { get; set; }

    /// <summary>
    /// Salario
    /// </summary>
    public string? Salario { get; set; }

    /// <summary>
    /// Grupo sanguineo
    /// </summary>
    public int? GrupoSanguineo { get; set; }

    /// <summary>
    /// Factor RH
    /// </summary>
    public int? FactorRh { get; set; }

    public int? EstadoSerologicoIngreso { get; set; }

    public int? PositivoConfirmado { get; set; }

    public DateTime? FechaPositivoConfirmado { get; set; }

    /// <summary>
    /// Vía de parto [PEDIATRICO_M_VIA_PARTO]
    /// </summary>
    public int? ViaParto { get; set; }

    /// <summary>
    /// Tipo de presentación [PEDIATRICO_M_TIPO_PRESENTACION]
    /// </summary>
    public int? TipoPresentacion { get; set; }

    /// <summary>
    /// Num orden en nacimiento
    /// </summary>
    public int? NumOrdenNacimiento { get; set; }

    /// <summary>
    /// Amniorrexis [PEDIATRICO_M_AMNIORREXIS]
    /// </summary>
    public int? Amniorrexis { get; set; }

    /// <summary>
    /// Tiempo de bolsa rota (minutas)
    /// </summary>
    public int? TiempoBolsaRota { get; set; }

    /// <summary>
    /// Procedimientos invasivos parto [PEDIATRICO_M_PROC_INVASIVOS]
    /// </summary>
    public int? ProcInvasivos { get; set; }

    /// <summary>
    /// Profilaxis antirretroviral intra parto [PEDIATRICO_M_PROF_ARV]
    /// </summary>
    public int? ProfArv { get; set; }

    /// <summary>
    /// Aspecto líquido amniótico [PEDIATRICO_M_ASPECTO_LIQUIDO]
    /// </summary>
    public int? AspectoLiquido { get; set; }

    /// <summary>
    /// Apgar (num)
    /// </summary>
    public int? Apgar { get; set; }

    /// <summary>
    /// Saturación oxigeno en el niño/a (0-100%)
    /// </summary>
    public int? SaturacionOxigeno { get; set; }

    /// <summary>
    /// Fecha inicio de lactancia materna
    /// </summary>
    public DateTime? FechaLactanciaInicio { get; set; }

    /// <summary>
    /// Fecha fin de lactancia materna
    /// </summary>
    public DateTime? FechaLactanciaFin { get; set; }

    /// <summary>
    /// Grupo de transmision
    /// </summary>
    public int? GrupoTransmision { get; set; }

    /// <summary>
    /// Fecha de primero positivo
    /// </summary>
    public DateTime? FechaVih { get; set; }

    /// <summary>
    /// Tipo de centro en los que se realiza la prueba VIH
    /// </summary>
    public int? TipoCentro { get; set; }

    /// <summary>
    /// Otro tipo de centro
    /// </summary>
    public string? OtroTipoCentro { get; set; }

    public int? LugarVih { get; set; }

    /// <summary>
    /// PAC_M_SITUACIONVIH_RAZON
    /// </summary>
    public int? RazonTest { get; set; }

    /// <summary>
    /// Si tiene test de VIH antes
    /// </summary>
    public int? TestVihprevio { get; set; }

    /// <summary>
    /// Fecha de ultimo VIH negativo
    /// </summary>
    public DateTime? FechaUltimoVihneg { get; set; }

    /// <summary>
    /// Control VIH iniciado aqui
    /// </summary>
    public int? ControlVihiniciadoAqui { get; set; }

    /// <summary>
    /// Tratamiento ARV previo
    /// </summary>
    public int? TratamientoArvprevio { get; set; }

    /// <summary>
    /// Fecha orientacion
    /// </summary>
    public DateTime? FechaOrientacion { get; set; }

    /// <summary>
    /// Lugar de orientacion
    /// </summary>
    public int? LugarOrientacion { get; set; }

    /// <summary>
    /// Añyo probable de infeccion
    /// </summary>
    public int? AnyoProbableInfeccion { get; set; }

    /// <summary>
    /// Fecha y tiempo de modificacion
    /// </summary>
    public DateTime? FechaModificacion { get; set; }

    public virtual PediatricoMAmniorrexi? AmniorrexisNavigation { get; set; }

    public virtual PediatricoMAspectoLiquido? AspectoLiquidoNavigation { get; set; }

    public virtual MDepartamento? DepartamentoNacimientoNavigation { get; set; }

    public virtual MDepartamento? DepartamentoResidenciaNavigation { get; set; }

    public virtual PacMEstadocivil? EstadoCivilNavigation { get; set; }

    public virtual PacMEtnium? EtniaNavigation { get; set; }

    public virtual MPositivoNegativo? FactorRhNavigation { get; set; }

    public virtual PacMGruposanguineo? GrupoSanguineoNavigation { get; set; }

    public virtual PacMGenero IdGeneroNavigation { get; set; } = null!;

    public virtual MMunicipio? MunicipioNacimientoNavigation { get; set; }

    public virtual MMunicipio? MunicipioResidenciaNavigation { get; set; }

    public virtual PacMNiveleducativo? NivelEducativoNavigation { get; set; }

    public virtual PacMPai? PaisNacimientoNavigation { get; set; }

    public virtual PacMPai? PaisResidenciaNavigation { get; set; }

    public virtual PediatricoMProcInvasivo? ProcInvasivosNavigation { get; set; }

    public virtual PediatricoMProfArv? ProfArvNavigation { get; set; }

    public virtual PacMReligion? ReligionNavigation { get; set; }

    public virtual PacMSituacionlaboral? SituacionLaboralNavigation { get; set; }

    public virtual PediatricoMTipoPresentacion? TipoPresentacionNavigation { get; set; }

    public virtual PediatricoMViaParto? ViaPartoNavigation { get; set; }
}

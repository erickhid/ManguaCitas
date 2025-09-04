using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class PacBasalesTmp
{
    public int IdPaciente { get; set; }

    public string PrimerNombre { get; set; } = null!;

    public string? SegundoNombre { get; set; }

    public string PrimerApellido { get; set; } = null!;

    public string? SegundoApellido { get; set; }

    public string? NumHospitalaria { get; set; }

    public string? NumConsejeria { get; set; }

    public int IdGenero { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public int? DepartamentoNacimiento { get; set; }

    public int? MunicipioNacimiento { get; set; }

    public int? PaisNacimiento { get; set; }

    public string? Cedula { get; set; }

    public string? Direccion { get; set; }

    public string? TelefonoFijo { get; set; }

    public string? TelefonoMovil { get; set; }

    public int? DepartamentoResidencia { get; set; }

    public int? MunicipioResidencia { get; set; }

    public int? PaisResidencia { get; set; }

    public int? Etnia { get; set; }

    public int? Religion { get; set; }

    public int? EstadoCivil { get; set; }

    public int? NumHijos { get; set; }

    public int? NivelEducativo { get; set; }

    public int? SituacionLaboral { get; set; }

    public string? Salario { get; set; }

    public string? Medico { get; set; }

    public bool Consentimiento { get; set; }

    public int? GrupoSanguineo { get; set; }

    public int? FactorRh { get; set; }

    public DateTime? Fecha1Visita { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public int? EstadoSerologicoIngreso { get; set; }

    public int? PositivoConfirmado { get; set; }

    public DateTime? FechaPositivoConfirmado { get; set; }

    public int? TrasladoDe { get; set; }

    public string? TrasladoNhc { get; set; }

    public int? ComunidadLinguistica { get; set; }

    public string? NumeroIgss { get; set; }
}

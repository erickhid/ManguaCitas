using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class Duplicado
{
    public int Idauto { get; set; }

    public string? Idmangua { get; set; }

    public int? Idpaciente { get; set; }

    public string? Nhc { get; set; }

    public string? PrimerNombre { get; set; }

    public string? SegundoNombre { get; set; }

    public string PrimerApellido { get; set; } = null!;

    public string? SegundoApellido { get; set; }

    public string? NumHospitalaria { get; set; }

    public string? NumConsejeria { get; set; }

    public string Sexo { get; set; } = null!;

    public DateTime? Fechanacimiento { get; set; }

    public string? DeptoNacimiento { get; set; }

    public string? MunicipioNacimiento { get; set; }

    public string? PaisNacimiento { get; set; }

    public string? Cedula { get; set; }

    public string? Direccion { get; set; }

    public string? TelefonoFijo { get; set; }

    public string? TelefonoMovil { get; set; }

    public string? DeptoResidencia { get; set; }

    public string? MunicipioResidencia { get; set; }

    public string? Medico { get; set; }

    public DateTime? Fecha1visita { get; set; }

    public DateTime? Ultimavisita { get; set; }

    public string? Uai { get; set; }
}

using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class V1añoDiagnostico
{
    public int IdPaciente { get; set; }

    public int? Cohorte { get; set; }

    public string? Nhc { get; set; }

    public int IdGenero { get; set; }

    public string? FechaNacimiento { get; set; }

    public int? PaisNacimiento { get; set; }

    public int? DepartamentoNacimiento { get; set; }

    public int? MunicipioNacimiento { get; set; }

    public string? Fecha1Visita { get; set; }

    public int? OrientacionSexual { get; set; }

    public int? MotivoBaja { get; set; }

    public string? FechaBaja { get; set; }

    public string? FechaAnalitica { get; set; }

    public double? Cd4 { get; set; }

    public int? VihcvbDna { get; set; }

    public int? Arv { get; set; }

    public string? FechaInicioArv { get; set; }

    public string? FechaFinArv { get; set; }

    public int? Profilaxis { get; set; }

    public string? FechaInicioProf { get; set; }

    public string? FechaFinProf { get; set; }

    public string? Enfermedad { get; set; }

    public string? FechaEnfermedad { get; set; }
}

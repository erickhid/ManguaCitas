using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class CriteriosDefinicionGv
{
    public int Id { get; set; }

    public int? IdPaciente { get; set; }

    public string? NewGrupoVulnerabilidad { get; set; }

    public string? GrupoVulnerabilidad { get; set; }

    public string? OrientacionSexual { get; set; }

    public string? Genero { get; set; }

    public DateOnly? FechaGrupoVulneravilidad { get; set; }
}

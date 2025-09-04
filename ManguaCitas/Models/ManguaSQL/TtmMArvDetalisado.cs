using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class TtmMArvDetalisado
{
    public int Id { get; set; }

    public int IdArv { get; set; }

    public string? NomArv { get; set; }

    public string? TipoArv { get; set; }

    public string? Nom { get; set; }

    public byte? An { get; set; }

    public byte? Nan { get; set; }

    public byte? Ip { get; set; }

    public int? MedCodigo { get; set; }

    public int? Tipo { get; set; }
}

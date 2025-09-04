using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class CcPacErr
{
    public int IdPacErr { get; set; }

    public string? ErrCode { get; set; }

    public int? IdPaciente { get; set; }

    public int ErrStatus { get; set; }

    public int? ErrCausa { get; set; }

    public DateTime? Fecha { get; set; }

    public string? NomCampo1 { get; set; }

    public string? Campo1 { get; set; }

    public string? NomCampo2 { get; set; }

    public string? Campo2 { get; set; }

    public string? NomCampo3 { get; set; }

    public string? Campo3 { get; set; }

    public string? NomCampo4 { get; set; }

    public string? Campo4 { get; set; }

    public string? NomCampo5 { get; set; }

    public string? Campo5 { get; set; }

    public string? NomCampo6 { get; set; }

    public string? Campo6 { get; set; }

    public string? NomCampo7 { get; set; }

    public string? Campo7 { get; set; }

    public string? NomCampo8 { get; set; }

    public string? Campo8 { get; set; }

    public string? NomCampo9 { get; set; }

    public string? Campo9 { get; set; }

    public string? Comment { get; set; }

    public byte Deleted { get; set; }

    public DateTime? FechaModificacion { get; set; }
}

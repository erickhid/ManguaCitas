using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos imágenes del paciente
/// </summary>
public partial class Imagen
{
    public int IdImagenPaciente { get; set; }

    public int? IdPaciente { get; set; }

    public int? TipoImagen { get; set; }

    public int? ValorImagen { get; set; }

    public DateTime? FechaImagen { get; set; }

    public string? Alteracion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual ImgMImagen? TipoImagenNavigation { get; set; }

    public virtual MNanr? ValorImagenNavigation { get; set; }
}

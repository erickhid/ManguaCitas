using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento tipos de imágenes
/// </summary>
public partial class ImgMImagen
{
    public int IdImagen { get; set; }

    public string? NomImagen { get; set; }

    public virtual ICollection<Imagen> Imagens { get; set; } = new List<Imagen>();
}

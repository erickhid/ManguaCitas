using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacGrupofamiliar
{
    public int IdGrupoFamiliar { get; set; }

    public int IdBasalesTs { get; set; }

    public int IdPaciente { get; set; }

    public DateTime Fecha { get; set; }

    public string? Nombre { get; set; }

    public int? IdTipoRelacion { get; set; }

    public int? Edad { get; set; }

    public int? IdNivelEducativo { get; set; }

    public int? IdSituacionLaboral { get; set; }

    public short? Ingreso { get; set; }

    public string? ConoceDx { get; set; }

    public string? Estatus { get; set; }

    public string? Usuario { get; set; }

    public DateTime? FechaModificacion { get; set; }
}

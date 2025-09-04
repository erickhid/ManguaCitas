using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Grupos de Transmisión
/// </summary>
public partial class PacMGrupotransmision
{
    public int IdGrupoTransmision { get; set; }

    public string? NomGrupoTransmision { get; set; }
}

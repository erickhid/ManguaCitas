using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacBasalesProbidentificado
{
    public int IdBasalesProbIdentificados { get; set; }

    public int IdBasalesTs { get; set; }

    public DateTime Fecha { get; set; }

    public int ProbIdentificados { get; set; }

    public string? Usuario { get; set; }
}

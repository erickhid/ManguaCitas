using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Models.TablasGeneradas;

public partial class CohortePaciente
{
    [Key]
    public int IdCohortePaciente { get; set; }

    public int IdPaciente { get; set; }

    public int IdMedico { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ColorCohorte { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaAsignacion { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UsuarioAsigna { get; set; }
}

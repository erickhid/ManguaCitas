using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Models.TablasGeneradas;

public partial class ReasignacionesTemporale
{
    [Key]
    public int IdReasignacion { get; set; }

    public int IdPaciente { get; set; }

    public int IdMedicoOriginal { get; set; }

    public int IdMedicoTemporal { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaReasignacion { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UsuarioReasigna { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaRetornoCohorte { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UsuarioRetornaCohorte { get; set; }

    public bool? EstatusReasignacion { get; set; }
}

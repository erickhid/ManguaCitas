using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Models.TablasGeneradas;

[Table("CoberturasEncamamiento")]
public partial class CoberturasEncamamiento
{
    [Key]
    public int IdCobertura { get; set; }

    public int IdMedico { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaCrea { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UsuarioCrea { get; set; }

    public bool? EstatusCobertura { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Models.TablasGeneradas;

[Table("LogCargaMedica")]
public partial class LogCargaMedica
{
    [Key]
    public int IdLog { get; set; }

    public int? IdMedico { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Fecha { get; set; }

    [StringLength(50)]
    public string? Evento { get; set; }

    public int? CantidadPacientes { get; set; }

    [StringLength(50)]
    public string? Usuario { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Models.TablasGeneradas;

public partial class Medico
{
    [Key]
    public int IdMedico { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;
    
    public int? IdEspecialidad { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ColorCohorte { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaCrea { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UsuarioCrea { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UsuarioMedico { get; set; }

    public bool EstatusMedico { get; set; }

    [Column("NombreCorto")]
    [StringLength(30)]
    public string? NombreCorto { get; set; }
}

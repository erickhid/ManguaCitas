using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacPacientesT
{
    public int IdPacienteTs { get; set; }

    public int? IdPaciente { get; set; }

    public string? Nhc { get; set; }

    public int? IdPais { get; set; }

    public int? IdDepartamento { get; set; }

    public int? IdMunicipio { get; set; }

    public int? IdZona { get; set; }

    public string? Direccion { get; set; }

    public string? Telefono1 { get; set; }

    public string? Telefono2 { get; set; }

    public string? Telefono3 { get; set; }

    public string? Telefono4 { get; set; }

    public string? PerteneceTelefono1 { get; set; }

    public string? PerteneceTelefono2 { get; set; }

    public string? PerteneceTelefono3 { get; set; }

    public string? PerteneceTelefono4 { get; set; }

    public string? ConoceTxtelefono1 { get; set; }

    public string? ConoceTxtelefono2 { get; set; }

    public string? ConoceTxtelefono3 { get; set; }

    public string? ConoceTxtelefono4 { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int? UsuarioCrea { get; set; }

    public string? EntregoDpi { get; set; }

    public string? Observaciones { get; set; }
}

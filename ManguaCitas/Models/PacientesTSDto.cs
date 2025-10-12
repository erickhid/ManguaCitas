namespace ManguaCitas.Models
{
    public class PacientesTSDto
    {
        public int IdPaciente { get; set; }
        public string? NHC { get; set; }
        public string? Direccion { get; set; }
        public string? Observaciones { get; set; }
        public string? EntregoDPI { get; set; }

        public int? IdPais { get; set; }
        public int? IdDepartamento { get; set; }
        public int? IdMunicipio { get; set; }
        public int? IdZona { get; set; }

        public string? Telefono1 { get; set; }
        public string? Telefono2 { get; set; }
        public string? Telefono3 { get; set; }
        public string? Telefono4 { get; set; }

        public string? PerteneceTelefono1 { get; set; }
        public string? PerteneceTelefono2 { get; set; }
        public string? PerteneceTelefono3 { get; set; }
        public string? PerteneceTelefono4 { get; set; }

        public string? ConoceTXTelefono1 { get; set; }
        public string? ConoceTXTelefono2 { get; set; }
        public string? ConoceTXTelefono3 { get; set; }
        public string? ConoceTXTelefono4 { get; set; }

        public string? PerteneceTelefono1Desc { get; set; }
        public string? PerteneceTelefono2Desc { get; set; }
        public string? PerteneceTelefono3Desc { get; set; }
        public string? PerteneceTelefono4Desc { get; set; }

        public string? Nombre { get; set; }
    }

}

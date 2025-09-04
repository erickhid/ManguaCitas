namespace ManguaCitas.ViewModels
{
    public class PacienteCompletoViewModel
    {
        public string NHC { get; set; }
        public string Nombre { get; set; }
        public string? Apellido { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string? Edad { get; set; }
        public string? Cedula { get; set; }
        public string? Direccion { get; set; }
        public int? Pais { get; set; }
        public int? Departamento { get; set; }
        public int? Municipio { get; set; }
        public int? Zona { get; set; }
        public string? EntregoDPI { get; set; }
        public string? Descripcion { get; set; }
        public string? NumHospitalaria { get; set; }
        public string? NombreMedico { get; set; }
        public int? IdMedico { get; set; }

        public List<TelefonoViewModel> Telefonos { get; set; } = new();
    }

    public class TelefonoViewModel
    {
        public string Numero { get; set; }
        public string Dueno { get; set; }
        public string ConoceDx { get; set; }
    }

}

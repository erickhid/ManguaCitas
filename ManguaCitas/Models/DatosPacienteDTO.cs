namespace ManguaCitas.Models
{
    public class DatosPacienteDTO
    {
        public string NHC { get; set; }
        public string Cedula { get; set; }
        public bool EntregoDPI { get; set; }
        public string Direccion { get; set; }
        public int Pais { get; set; }
        public int Departamento { get; set; }
        public int Municipio { get; set; }
        public string Zona { get; set; }
        public string Descripcion { get; set; } // <- este es independiente de teléfonos

        public List<TelefonoDTO> Telefonos { get; set; }
    }

    public class TelefonoDTO
    {
        public string Numero { get; set; }
        public string Dueno { get; set; }
        public bool ConoceDx { get; set; }
    }

}

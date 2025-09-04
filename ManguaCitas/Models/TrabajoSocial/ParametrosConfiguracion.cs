using System.ComponentModel.DataAnnotations;

namespace ManguaCitas.Models.TrabajoSocial
{
    public class ParametrosConfiguracion
    {
        [Key]
        public string NombreParametro { get; set; }

        [Required]
        [Display(Name = "Valor del Parámetro")]
        public int ValorParametro { get; set; }
    }
}
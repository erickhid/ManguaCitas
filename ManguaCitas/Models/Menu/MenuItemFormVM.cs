using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ManguaCitas.Models.Menu
{
    public class MenuItemFormVM
    {
        public int? Id { get; set; }

        [Display(Name = "Menú padre")]
        public int? ParentId { get; set; }

        [Required, StringLength(100)]
        public string Titulo { get; set; } = "";

        [Display(Name = "Controller")]
        public string? Controller { get; set; }

        [Display(Name = "Action")]
        public string? Action { get; set; }

        [Display(Name = "Area")]
        public string? Area { get; set; }

        [Display(Name = "URL (opcional, tiene prioridad si se llena)")]
        public string? Url { get; set; }

        [Display(Name = "Icono (FontAwesome)")]
        public string? IconCss { get; set; }

        [Display(Name = "Orden")]
        public int Orden { get; set; } = 0;

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        public bool IsContainer { get; set; } = false;

        // Perfiles (IdPerfil) seleccionados
        [Display(Name = "Perfiles con acceso")]
        public List<int> SelectedPerfilIds { get; set; } = new();

        // Catálogos para selects/checkboxes
        public List<(int Id, string Texto, int Nivel)> ParentsForSelect { get; set; } = new();
        public List<(int IdPerfil, string Nombre)> PerfilesDisponibles { get; set; } = new();
    }
}

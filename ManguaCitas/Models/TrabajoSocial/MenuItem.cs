namespace ManguaCitas.Models.TrabajoSocial
{
    public class MenuItem
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public string Titulo { get; set; } = "";
        public string? Controller { get; set; }
        public string? Action { get; set; }
        public string? Area { get; set; }
        public string? Url { get; set; }
        public string? IconCss { get; set; }
        public int Orden { get; set; }
        public bool Activo { get; set; } = true;

        public List<MenuPerfil> Perfiles { get; set; } = new();
        public List<MenuUbicacion> Ubicaciones { get; set; } = new();

        // No mapeado (árbol)
        public List<MenuItem> Children { get; set; } = new();
    }
}

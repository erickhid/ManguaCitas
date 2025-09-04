namespace ManguaCitas.Models.Menu
{
    public class MenuDeleteVM
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = "";
        public string? Controller { get; set; }
        public string? Action { get; set; }
        public string? Area { get; set; }
        public string? Url { get; set; }
        public string? IconCss { get; set; }

        public bool HasChildren { get; set; }
        public int DescendantsCount { get; set; }

        // (Opcional) para mostrar con qué perfiles está asociado
        public List<int> PerfilIds { get; set; } = new();
    }
}

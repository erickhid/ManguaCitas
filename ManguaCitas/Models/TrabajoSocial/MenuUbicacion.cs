namespace ManguaCitas.Models.TrabajoSocial
{
    public class MenuUbicacion
    {
        public int MenuId { get; set; }        // <<-- existe en la tabla
        public int IdDBAcceso { get; set; }
        public MenuItem? Menu { get; set; }    // <<-- renombrado (antes: MenuItem)
    }
}

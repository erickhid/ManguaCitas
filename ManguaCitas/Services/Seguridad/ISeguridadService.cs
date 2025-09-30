using System.Collections.Generic;
using System.Threading.Tasks;

namespace ManguaCitas.Services.Seguridad
{
    public interface ISeguridadService
    {
        Task<List<MenuItemDto>> ObtenerMenuUsuarioAsync(int idUsuario, int idPerfil, string? ubicacion);
    }

    public class MenuItemDto
    {
        public int IdMenu { get; set; }
        public string Titulo { get; set; } = "";
        public string? Icono { get; set; }
        public string? Url { get; set; }
        public int Orden { get; set; }
        public int? IdPadre { get; set; }
    }
}

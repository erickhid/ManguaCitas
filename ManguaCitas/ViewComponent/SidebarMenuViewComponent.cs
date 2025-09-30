using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ManguaCitas.Services.Seguridad;
using System.Security.Claims;

namespace ManguaCitas.ViewComponents
{
    public class SidebarMenuViewComponent : ViewComponent
    {
        private readonly ISeguridadService _seguridad;
        public SidebarMenuViewComponent(ISeguridadService seguridad) => _seguridad = seguridad;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Tomamos del ticket de autenticación, como ya haces en tu app:
            var user = HttpContext.User as ClaimsPrincipal; // <- asegura ClaimsPrincipal

            var idUsuarioStr = user?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new InvalidOperationException("Claim NameIdentifier no encontrado");
            var idPerfilStr = user?.FindFirstValue("idPerfil")
                ?? throw new InvalidOperationException("Claim idPerfil no encontrado");

            var idUsuario = int.Parse(idUsuarioStr);
            var idPerfil = int.Parse(idPerfilStr);
            var ubicacion = user?.FindFirstValue("ubicacion");

            var menus = await _seguridad.ObtenerMenuUsuarioAsync(idUsuario, idPerfil, ubicacion);
            return View(menus);
        }
    }
}

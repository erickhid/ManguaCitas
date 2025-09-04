using Microsoft.AspNetCore.Mvc;
using ManguaCitas.Services;
using System.Threading.Tasks;

public class SidebarMenuViewComponent : ViewComponent
{
    private readonly IMenuService _menuService;

    public SidebarMenuViewComponent(IMenuService menuService)
    {
        _menuService = menuService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var items = await _menuService.GetMenuAsync(HttpContext.User);
        return View(items);
    }
}

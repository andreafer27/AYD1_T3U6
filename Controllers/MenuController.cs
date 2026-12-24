using MenuCafeteria.Services;
using Microsoft.AspNetCore.Mvc;

namespace MenuCafeteria.Controllers;

public class MenuController : Controller
{
    private readonly IMenuService _menuService;

    public MenuController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var productosActivos = _menuService.ObtenerActivos();
        return View(productosActivos);
    }
}
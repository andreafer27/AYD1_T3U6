using MenuCafeteria.Services;
using Microsoft.AspNetCore.Mvc;

namespace MenuCafeteria.Controllers;

public class MenuAdminController : Controller
{
    private readonly IMenuService _menuService;

    public MenuAdminController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var productos = _menuService.ObtenerTodos();
        return View(productos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        _menuService.CambiarEstado(id);
        return RedirectToAction(nameof(Index));
    }
}
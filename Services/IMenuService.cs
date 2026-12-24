using MenuCafeteria.Models;

namespace MenuCafeteria.Services;

public interface IMenuService
{
    IReadOnlyList<Producto> ObtenerTodos();
    IReadOnlyList<Producto> ObtenerActivos();
    void CambiarEstado(int id);
}
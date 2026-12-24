using MenuCafeteria.Models;

namespace MenuCafeteria.Services;

public class MenuService : IMenuService
{
    private readonly List<Producto> _productos =
    [
        new Producto { Id = 1, Nombre = "Café Americano", Categoria = "Bebidas", Precio = 12.00m, Activo = true },
        new Producto { Id = 2, Nombre = "Capuchino", Categoria = "Bebidas", Precio = 18.00m, Activo = true },
        new Producto { Id = 3, Nombre = "Sandwich de Pollo", Categoria = "Comida", Precio = 25.00m, Activo = true },
        new Producto { Id = 4, Nombre = "Empanada de Queso", Categoria = "Snacks", Precio = 10.00m, Activo = false },
        new Producto { Id = 5, Nombre = "Jugo de Naranja", Categoria = "Bebidas", Precio = 15.00m, Activo = true }
    ];

    public IReadOnlyList<Producto> ObtenerTodos() => _productos;

    public IReadOnlyList<Producto> ObtenerActivos() =>
        _productos.Where(p => p.Activo).ToList();

    public void CambiarEstado(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        if (producto is not null)
        {
            producto.Activo = !producto.Activo;
        }
    }
}
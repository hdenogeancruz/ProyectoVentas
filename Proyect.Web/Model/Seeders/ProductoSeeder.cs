using Proyect.Web.Model.Entities;

namespace Proyect.Web.Model.Seeders
{
    public static class ProductoSeeder
    {
        public static List<Producto> ObtenerProductos()
        {
            return new List<Producto>
            {
                new Producto(1, "Laptop", 1500),
                new Producto(2, "Mouse", 25),
                new Producto(3, "Teclado", 45)
            };
        }
    }
}


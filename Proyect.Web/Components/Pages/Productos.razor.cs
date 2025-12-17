using Proyect.Web.Model.Entities;
using Proyect.Web.Model.Seeders;

namespace Proyect.Web.Components.Pages
{
    public partial class Productos
    {
        private List<Producto> productos = new();
        private Producto productoForm = new();
        private bool mostrarFormulario = false;
        private bool editando = false;

        protected override async Task OnInitializedAsync()
        {
            productos = ProductoSeeder.ObtenerProductos();
        }

        protected void Editar(Producto producto)
        {
            productoForm = new Producto(producto.Id, producto.Nombre, producto.Precio);
            editando = true;
            mostrarFormulario = true;
        }

        protected void Eliminar(Producto producto)
        {
            productos.Remove(producto);
        }

        protected void NuevoProducto()
        {
            productoForm = new Producto();
            editando = false;
            mostrarFormulario = true;
        }

        protected void Guardar()
        {
            if (editando)
            {
                var producto = productos.First(p => p.Id == productoForm.Id);
                producto.Nombre = productoForm.Nombre;
                producto.Precio = productoForm.Precio;
            }
            else
            {
                productoForm.Id = productos.Any() ? productos.Max(p => p.Id) + 1 : 1;
                productos.Add(productoForm);
            }

            mostrarFormulario = false;
        }

        protected void Cancelar()
        {
            mostrarFormulario = false;
        }
    }
}

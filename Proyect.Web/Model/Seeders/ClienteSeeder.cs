using Proyect.Web.Model.Entities;

namespace Proyect.Web.Model.Seeders
{
    public static class ClienteSeeder
    {
        public static List<Cliente> ObtenerClientes()
        {
            List<Cliente> clientes = new List<Cliente>();

            Cliente pepe = new Cliente()
            {
                Id = 1,
                Nombre = "Pepe",
                Apellido = "Lopez",
                Email = ""
            };
            clientes.Add(pepe);

            Cliente maria = new Cliente();
            maria.Id = 2;
            maria.Nombre = "Maria";
            maria.Apellido = "Gomez";
            maria.Email = "";
            clientes.Add(maria);

            //cale pal profe jejeje
            Cliente juan = new Cliente(id:3, nombre: "Juan", string apellido: "Martinez", string email:"");
            {
                Id = 3,
                Nombre = "Juan",
                Apellido = "Martinez",
                Email = ""
            };
            return clientes;
        }
    }
}

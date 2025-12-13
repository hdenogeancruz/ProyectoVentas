using Proyect.Web.Model.Entities;
using Proyect.Web.Model.Seeders;

namespace Proyect.Web.Components.Pages
{
    public partial class Clientes
    {
        private List<Cliente> clientes = new List<Cliente>();
        private Cliente clienteForm = new();
        private bool mostrarFormulario = false;
        private bool editando = false;
        protected override async Task OnInitializedAsync()
        {
            clientes = ClienteSeeder.ObtenerClientes();
        }

        protected void Editar(Cliente cliente)
        {
            clienteForm = new Cliente(cliente.Id, cliente.Nombre, cliente.Apellido, cliente.Email);
            editando = true;
            mostrarFormulario = true;
        }

        protected void Eliminar(Cliente cliente)
        {
            clientes.Remove(cliente);
        }
        protected void NuevoCliente()
        {
            clienteForm = new Cliente();
            editando = false;
            mostrarFormulario = true;
        }
        protected void Guardar()
        {
            if (editando)
            {
                var cliente = clientes.First(c => c.Id == clienteForm.Id);
                cliente.Nombre = clienteForm.Nombre;
                cliente.Apellido = clienteForm.Apellido;
                cliente.Email = clienteForm.Email;
            }
            else
            {
                clienteForm.Id = clientes.Any() ? clientes.Max(c => c.Id) + 1 : 1;
                clientes.Add(clienteForm);
            }

            mostrarFormulario = false;
        }
        protected void Cancelar()
        {
            mostrarFormulario = false;
        }

    }
}

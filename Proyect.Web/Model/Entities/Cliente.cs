namespace Proyect.Web.Model.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }

        public Cliente(int id = 0, string nombre = "", string apellido = "", string email = "")
        {
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
        }
    }
}

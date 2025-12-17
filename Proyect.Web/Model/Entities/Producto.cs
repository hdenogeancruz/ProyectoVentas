namespace Proyect.Web.Model.Entities
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        public Producto(int id = 0, string nombre = "", decimal precio = 0)
        {
            Id = id;
            Nombre = nombre;
            Precio = precio;
        }
    }
}

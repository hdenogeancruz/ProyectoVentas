namespace Proyect.Web.Model.Entities
{
    public class Venta
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public decimal SubTotal { get; set; }
        public decimal Impuestos { get; set; }
        public decimal Total { get; set; }

        // Relación con VentaDetalle
        public List<VentaDetalle> Detalles { get; set; } = new();
    }
}



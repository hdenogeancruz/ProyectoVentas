namespace Proyect.Web.Model.Entities
{
    public class VentaDetalle
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public int ProductoId { get; set; }

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public decimal Importe
        {
            get { return Cantidad * PrecioUnitario; }
        }
    }
}

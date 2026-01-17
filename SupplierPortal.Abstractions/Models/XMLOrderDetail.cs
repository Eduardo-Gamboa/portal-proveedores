namespace SupplierPortal.Abstractions.Models
{
    public class XMLOrderDetail
    {
        public string Id { get; set; }
        public string Descripcion { get; set; }
        public double Cantidad { get; set; }
        public double CantidadDisponible { get; set; }
        public double PrecioUnitario { get; set; }
    }
}

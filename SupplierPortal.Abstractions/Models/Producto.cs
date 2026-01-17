namespace SupplierPortal.Abstractions.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string RecepcionSKU { get; set; }
        public string RecepcionDescripcion { get; set; }
        public double RecepcionCantidad { get; set; }
        public double TotalElementos { get; set; }
        public double RecepcionPrecio { get; set; }
        public double RecepcionTotal => RecepcionCantidad * RecepcionPrecio;
        public string? XMLSKU { get; set; }
        public string? PrevioXMLSKU { get; set; }
        public string? XMLDescripcion { get; set; }
        public double XMLCantidad { get; set; }
        public double XMLIVA { get; set; }
        public double XMLPrecio { get; set; }
        public double XMLDescuento { get; set; }
        public double XMLTotal => XMLCantidad * XMLPrecio; 
    }
}

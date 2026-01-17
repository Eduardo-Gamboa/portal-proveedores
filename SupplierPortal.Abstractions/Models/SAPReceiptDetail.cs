namespace SupplierPortal.Abstractions.Models
{
    public class SAPReceiptDetail
    {
        public string NoOrden { get; set; }
        public string CodigoEmpresa { get; set; }
        public string Sucursal { get; set; }
        public string DocumentoId { get; set; }
        public string NumeroEntrada { get; set; }
        public string Proveedor { get; set; }
        public string EjercicioFiscal { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string TextoDocumento { get; set; }
        public string Referencia { get; set; }
        public string NoPartida { get; set; }
        public string IdMaterial { get; set; }
        public string AlmacenEntrada { get; set; }
        public string Lote { get; set; }
        public double CantidadEntrada { get; set; }
        public string TipoMovimiento { get; set; }
        public string UnidadMedida { get; set; }        
        public string CodigoImpuesto { get; set; }
        public string SKU { get; set; }
        public string Descripcion { get; set; }
        public double Cantidad { get; set; }
        public double PrecioUnitario { get; set; }
        public double PrecioNeto { get; set; }
    }
}

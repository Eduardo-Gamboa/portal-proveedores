namespace SupplierPortal.Abstractions.Models
{
    public class SAPInvoice
    {
        const string EGRESO = "EGRESO";
        public string? NoFactura { get; set; }
        public string Proveedor { get; set; }
        public string NoReferencia { get; set; }
        public string UUID { get; set; }
        public string TipoComprobante { get; set; }
        public double Importe { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime FechaPago { get; set; }
        public string Estado { get; set; }
        public string TieneComplemento { get; set; }
        public string RFCEmisor { get; set; }
        public string RFCReceptor { get; set; }
        public string Moneda { get; set; }
        public string EsNotaCredito { get; set; }

        public bool EsEgreso { get { return TipoComprobante.Trim().ToUpper() == EGRESO; } }
    }
}


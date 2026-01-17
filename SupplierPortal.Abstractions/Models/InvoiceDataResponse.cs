namespace SupplierPortal.Abstractions.Models
{
    public class InvoiceDataResponse: GenericResponse
    {
        public int FacturaId { get; set; }
        public string SupplierInvoice { get; set; }

        public int Year { get; set; }
    }
}

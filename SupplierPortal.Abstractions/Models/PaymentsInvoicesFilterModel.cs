namespace SupplierPortal.Abstractions.Models
{
    public class PaymentsInvoicesFilterModel
    {
        public string Supplier { get; set; }
        public string TipoPago { get; set; }
        public DateTime? StartDate { get; set; } = null;
        public DateTime? EndDate { get; set; } = null;
        public string DocumentoId { get; set; }
                
    }
}

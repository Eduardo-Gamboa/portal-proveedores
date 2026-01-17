namespace SupplierPortal.Abstractions.Models
{
    public class SAPBusinessPartner
    {
        public string Id { get; set; }      
        public string BusinessName { get; set; }
        public string? RFC { get; set; }
        public string? Email { get; set; }
        public int RolId { get; set; }
        public bool Enable { get; set; }
    }
}

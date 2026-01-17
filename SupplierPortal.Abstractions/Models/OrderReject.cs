namespace SupplierPortal.Abstractions.Models
{
    public class OrderReject
    {
        public int Id { get; set; }
        public string NoOrden { get; set; }
        public int FolioId { get; set; }
        public string IdDocumento { get; set; }
        public string SKU { get; set; }
        public DateTime? FechaRechazo { get; set; }
        public string MotivoRechazo { get; set; }
        public string CorreoEnvio { get; set; }
    }
}

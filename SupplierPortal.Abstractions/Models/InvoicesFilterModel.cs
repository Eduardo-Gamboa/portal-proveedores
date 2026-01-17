namespace SupplierPortal.Abstractions.Models
{
    public class InvoicesFilterModel
    {
        public string Supplier { get; set; }
        public string NoReference { get; set; } 
        public string Uuid { get; set; } = string.Empty;
        public string? DocumentType { get; set; } 
        public List<string> Status { get; set; }
        public DateTime? StartDate { get; set; } = null;
        public DateTime? EndDate { get; set; } = null;

        public InvoicesFilterModel()
        {
            NoReference = String.Empty;
            Uuid = String.Empty;
            Status = new List<string> ();
            StartDate = DateTime.Now.AddDays(-7);
            EndDate = DateTime.Now;
        }
        public void Clear()
        {
            NoReference = string.Empty;
            Uuid = string.Empty;
            DocumentType = null;
            StartDate = DateTime.Now.AddDays(-7);
            EndDate = DateTime.Now;
            Status = new List<string>(); 
        }       
    }
}

namespace SupplierPortal.Abstractions.Models
{
     public class OrderFilterModel
     {
          public string? Supplier { get; set; }
          public string? NoOrder { get; set; }
          public List<string> Branch { get; set; }
          public List<string> Plaza { get; set; }
          public string? OrderType { get; set; }
          public List<string> Status { get; set; }

          public DateTime? StartDate { get; set; }
          public DateTime? EndDate { get; set; }
          public OrderFilterModel()
          {
               Branch = new List<string>();
               Plaza = new List<string>();
               StartDate = DateTime.Now.AddDays(-7);
               EndDate = DateTime.Now;
          }
          public async Task Clear()
          {
               Supplier = null;
               NoOrder = null;
               OrderType = null;
               Branch = new List<string>();
               Plaza = new List<string>();
               Status = new List<string>();
               StartDate = DateTime.Now.AddDays(-7);
               EndDate = DateTime.Now;
          }          
     }
}

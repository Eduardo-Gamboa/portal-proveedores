using SupplierPortal.Abstractions.Models;

namespace SupplierPortal.Email.Models
{
     public class RejectEmailTemplateModel
     {
          public string Motivo { get; set; }
          public DateTime Date { get; set; }
          public SAPOrder Order { get; set; }
          public List<SAPOrderDetail> Details { get; set; }
     }
}

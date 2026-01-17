namespace SupplierPortal.Abstractions.Models
{
     public class InvoiceTaxDetails : GenericResponse
     {
          public int Id { get; set; }          
          public string TipoRetencionISR { get; set; }
          public string TipoRetencionIVA { get; set; }
          public string CodigoISR { get; set; }
          public string CodigoIVA { get; set; }
     }
}

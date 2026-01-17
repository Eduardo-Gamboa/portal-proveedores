using SupplierPortal.Abstractions.Models.CFDI;

namespace SupplierPortal.Abstractions.Models
{
     public class InvoiceResponse : GenericResponse
     {

          public string PathXml { get; set; }
          public string PathPdf { get; set; }
          public Comprobante Comprobante { get; set; }
          public bool EsNotaCredito { get; set; }
          public string Comprobantestr { get; set; }
          public List<SAPReceiptDetail> ReceiptDetails { get; set; }
          public InvoiceTaxDetails TaxDetails { get; set; }
          public InvoiceResponse(string message) : base(message)
          {

          }
          public InvoiceResponse() : base()
          {

          }
          public InvoiceResponse(bool result, string message) : base(result, message)
          {

          }


     }
}

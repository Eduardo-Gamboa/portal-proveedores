namespace SupplierPortal.HttpSap.Services
{
     public class PaymentsServices : IPaymentsServices
     {
          readonly IHttpSAPClientService _httpSapService;

          public PaymentsServices(IHttpSAPClientService httpSapService)
          {
               this._httpSapService = httpSapService;
          }
          public async Task<GenericResult<Payments>> GetPayments(string filter)
          {
               var response = await _httpSapService.Get<Payments>("ACCDOCREAD", $"{filter}");
               return new GenericResult<Payments>() { Result = response.Status, Data = response.Data, Errors = !string.IsNullOrEmpty(response.Errors) ? new List<string>() { response.Errors } : new List<string>() };
          }

          public async Task<GenericResult<Payments>> GetPaymentsBySupplierAndFilter(string supplier, string filter)
          {
               DataResult<Payments> response;
               if (string.IsNullOrEmpty(filter))
                    response = await _httpSapService.Get<Payments>("ACCDOCREAD ", $"?$filter=Supplier eq '{supplier}'");
               else
                    response = await _httpSapService.Get<Payments>("ACCDOCREAD ", $"?$filter=Supplier eq '{supplier}' and {filter}");
               return new GenericResult<Payments>() { Result = response.Status, Data = response.Data, Errors = !string.IsNullOrEmpty(response.Errors) ? new List<string>() { response.Errors } : new List<string>() };
          }

          public async Task<GenericResult<Payments>> GetPaymentsBySupplier(string supplier, string documentId)
          {
               if (string.IsNullOrEmpty(supplier))
                    return await GetPaymentsBySupplierAndFilter(supplier, $"OriginalReferenceDocument eq '{documentId}' and AccountingDocumentType eq 'RE' and AmountInTransactionCurrency lt 0");
               return await GetPaymentsBySupplierAndFilter(supplier, $"OriginalReferenceDocument eq '{documentId}' and Supplier eq '{supplier}' and AccountingDocumentType eq 'RE' and AmountInTransactionCurrency lt 0");
          }
          public async Task<GenericResult<Payments>> GetPaymentsByAccountingDocument(string supplier, string clearingAccountingDocument)
          {
               if (string.IsNullOrEmpty(supplier))
                    return await GetPaymentsBySupplierAndFilter(supplier, $"AccountingDocument eq '{clearingAccountingDocument}' and AccountingDocumentType eq 'KZ'");
               return await GetPaymentsBySupplierAndFilter(supplier, $"AccountingDocument eq '{clearingAccountingDocument}' and Supplier eq '{supplier}' and AccountingDocumentType eq 'ZP'");
          }
          public async Task<GenericResult<Payments>> GetInvoicePayments(string invoice, string supplier)
          {                
               var path = $"?$filter=AccountingDocumentType eq 'RE' and OriginalReferenceDocument eq '{invoice}' and Supplier eq '{supplier}'";
               DataResult<Payments>  response = await _httpSapService.Get<Payments>("ACCDOCREAD ", path);
               return new GenericResult<Payments>() { Result = response.Status, Data = response.Data, Errors = !string.IsNullOrEmpty(response.Errors) ? new List<string>() { response.Errors } : new List<string>() };
          }

          public async Task<GenericResult<Payments>> GetPaymentsBySupplierAndFilter(string supplier, PaymentsInvoicesFilterModel filter)
          {
               StringBuilder filterSAP = new StringBuilder();
               string creationDateFilter = "";
               string tipoDocumentoFilter = "";
               string documentoIdFilter = "";
               if (!String.IsNullOrEmpty(filter.TipoPago))
                    tipoDocumentoFilter = $"AccountingDocumentType eq '{filter.TipoPago}'";
               if (!String.IsNullOrEmpty(filter.DocumentoId))
                    documentoIdFilter = $"OriginalReferenceDocument eq '{filter.DocumentoId}'";
               if (filter.StartDate != null && filter.EndDate != null)
                    creationDateFilter = $"CreationDate ge datetime'{Convert.ToDateTime(filter.StartDate).Date.ToString("yyyy-MM-ddTHH:mm:ss")}' and CreationDate le datetime'{Convert.ToDateTime(filter.EndDate).Date.ToString("yyyy-MM-ddTHH:mm:ss")}'";
               if (!String.IsNullOrEmpty(tipoDocumentoFilter))
                    filterSAP.Append(tipoDocumentoFilter);
               if (!String.IsNullOrEmpty(documentoIdFilter))
                    filterSAP.AppendFormat("{0}{1}", filterSAP.Length > 0 ? "and " : "", documentoIdFilter);
               if (!String.IsNullOrEmpty(creationDateFilter))
                    filterSAP.AppendFormat("{0}{1}", filterSAP.Length > 0 ? "and " : "", creationDateFilter);
               return await GetPaymentsBySupplierAndFilter(supplier, $"{filterSAP}");
          }



     }
}

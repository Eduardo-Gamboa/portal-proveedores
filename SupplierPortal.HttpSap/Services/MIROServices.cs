using Newtonsoft.Json;

namespace SupplierPortal.HttpSap.Services
{
     public class MIROServices : IMIROServices
     {
          readonly IHttpSAPClientService _httpSapService;
          /// <summary>
          /// Inicializa una nueva instancia de <see cref="PurchaseOrdersService"/> 
          /// </summary>
          /// <param name="httpSapService">TConfiguracion de SAP.</param>
          public MIROServices(IHttpSAPClientService httpSapService)
          {
               this._httpSapService = httpSapService;
          }

          public async Task<GenericResult<MIROResponse>> SetInvoice(MIRORequest request)
          {
               var response = await _httpSapService.Post<MIROResponse>("MIRO ", $"", request.ConvertObjectToJson());
               return new GenericResult<MIROResponse>() { Result = response.Status, Data = response.Data, Errors = !string.IsNullOrEmpty(response.Errors) ? new List<string>() { response.Errors } : new List<string>() };
          }
          public async Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetInvoices(string filter)
          {
               var response = await _httpSapService.Get<GetMIROSupplierInvoicesResponse>("FACT_MIRO ", $"{filter}");
               return new GenericResult<GetMIROSupplierInvoicesResponse>() { Result = response.Status, Data = response.Data, Errors = !string.IsNullOrEmpty(response.Errors) ? new List<string>() { response.Errors } : new List<string>() };
          }
          public async Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetInvoicesBySupplier(string supplier, string filter)
          {
               DataResult<GetMIROSupplierInvoicesResponse> response;
               if (string.IsNullOrEmpty(filter))
                    response = await _httpSapService.Get<GetMIROSupplierInvoicesResponse>("FACT_MIRO ", $"?$filter=InvoicingParty eq '{supplier}'");
               else
                    response = await _httpSapService.Get<GetMIROSupplierInvoicesResponse>("FACT_MIRO ", $"?$filter=InvoicingParty eq '{supplier}' and {filter}");
               return new GenericResult<GetMIROSupplierInvoicesResponse>() { Result = response.Status, Data = response.Data, Errors = !string.IsNullOrEmpty(response.Errors) ? new List<string>() { response.Errors } : new List<string>() };
          }
          public async Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetSupplierInvoice(string id)
          {
               return await GetInvoices($"?$filter=SupplierInvoice eq '{id}'");
          }
          public async Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetInvoice(string id)
          {
               if (string.IsNullOrEmpty(id))
                    return new GenericResult<GetMIROSupplierInvoicesResponse>() { Result = false, Data = null, Errors = new List<string>() { "El id no puede ser nulo o vacío." } };

               // Intentar búsqueda con el ID original
               var result = await GetInvoices($"?$filter=JrnlEntryCntrySpecificRef1 eq '{id}'");

               // Si no se encontró y el ID tiene minúsculas, intentar con Mayúsculas
               if (result.Result && (result.Data?.Result == null || result.Data.Result.Count == 0))
               {
                    string upperId = id.ToUpper();
                    if (upperId != id)
                    {
                         return await GetInvoices($"?$filter=JrnlEntryCntrySpecificRef1 eq '{upperId}'");
                    }
               }
               
               return result;
          }
          public async Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetInvoiceReferences(string id)
          {
               var references = await GetInvoices($"?$filter=SupplierInvoice eq '{id}' and SupplierInvoiceIsCreditMemo eq 'X'");
               return references;
          }
          public async Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetInvoicesBySupplierAndFilter(string supplier, InvoicesFilterModel filter)
          {
               if (!String.IsNullOrEmpty(filter.NoReference))
               {
                    return await GetInvoicesBySupplier(supplier, $"");
               }
               if (!String.IsNullOrEmpty(filter.Uuid))
               {
                    return await GetInvoicesBySupplier(supplier, $"");
               }
               StringBuilder filterSAP = new StringBuilder();
               string creationDateFilter = $"CreationDate ge datetime'{Convert.ToDateTime(filter.StartDate).Date.ToString("yyyy-MM-ddTHH:mm:ss")}' and CreationDate le datetime'{Convert.ToDateTime(filter.EndDate).Date.ToString("yyyy-MM-ddTHH:mm:ss")}'";
               filterSAP.AppendFormat("{0}{1}", filterSAP.Length > 0 ? " and " : "", creationDateFilter);
               if (filter?.DocumentType is not null)
               {
                    filterSAP.Append($" and AccountingDocumentType eq '{filter.DocumentType}'");
                    if (filter?.DocumentType == "RE")
                    {
                         filterSAP.Append($" and SupplierInvoiceIsCreditMemo ne 'X'");
                         return await GetInvoicesBySupplier(supplier, $"{filterSAP}");
                    }
               }
               filterSAP.Append($" or SupplierInvoiceIsCreditMemo eq 'X'");
               return await GetInvoicesBySupplier(supplier, $"{filterSAP}");
          }
     }
}

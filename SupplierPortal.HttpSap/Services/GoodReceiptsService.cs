namespace SupplierPortal.HttpSap.Services
{
    public class GoodReceiptsService: IGoodReceiptsService
    {
        readonly IHttpSAPClientService _httpSapService;
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="GoodReceiptsService"/> 
        /// </summary>
        /// <param name="httpSapService">TConfiguracion de SAP.</param>
        public GoodReceiptsService(IHttpSAPClientService httpSapService)
        {
            this._httpSapService = httpSapService;
        }
        /// <summary>
        /// Obtiene las ordenes de compra
        /// </summary>
        /// <returns></returns>
        public async Task<GenericResult<GoodReceipt>> GetReceipts(string filter)
        {
            var response = await _httpSapService.Get<GoodReceipt>("GoodReceipt ", $"{filter}");
            return new GenericResult<GoodReceipt>() { Result = response.Status, Data = response.Data, Errors = !string.IsNullOrEmpty(response.Errors) ? new List<string>() { response.Errors } : new List<string>() };
        }
      
        public async Task<GenericResult<GoodReceipt>> GetReceiptDetails(List<(string, string)> ordersId )
        {
            StringBuilder filter = new StringBuilder();
            foreach (var order in ordersId)
            {
                filter.AppendFormat($"(PurchaseOrder eq '{order.Item1}' and Plant eq '{order.Item2}') or");
            }
            filter.Remove(filter.Length - 2, 2);
            return await GetReceipts($"?$filter={filter}");
        }

        public async Task<GenericResult<GoodReceipt>> GetReceiptDetails(string orderId, string branch)
        {
            return await GetReceipts($"?$filter=PurchaseOrder eq '{orderId}' and Plant eq '{branch}'");
        }
     
    }
}

namespace SupplierPortal.HttpSap.Services
{
    /// <summary>
    /// /  Implementación del servicio para las ordenes de servicios
    /// </summary>
    /// <seealso cref="SupplierPortal.HttpSap.Interfaces.IPurchaseOrdersService" />
    public class PurchaseOrdersService : IPurchaseOrdersService
    {
        readonly IHttpSAPClientService _httpSapService;
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="PurchaseOrdersService"/> 
        /// </summary>
        /// <param name="httpSapService">TConfiguracion de SAP.</param>
        public PurchaseOrdersService(IHttpSAPClientService httpSapService)
        {
            this._httpSapService = httpSapService;
        }
        /// <summary>
        /// Obtiene las ordenes de compra
        /// </summary>
        /// <returns></returns>
        public async Task<GenericResult<PurchaseOrders>> GetOrders(string filter)
        {
            var response = await _httpSapService.Get<PurchaseOrders>("PurchaseOrder ", $"{filter}");
            return new GenericResult<PurchaseOrders>() { Result = response.Status, Data = response.Data, Errors = !string.IsNullOrEmpty(response.Errors) ? new List<string>() { response.Errors } : new List<string>() };
        }
    
        public async Task<GenericResult<PurchaseOrders>> GetOrdersBySupplier(string supplier, string filter)
        {
            DataResult<PurchaseOrders> response;
            string finalFilter;

            if(string.IsNullOrEmpty (filter))
            {
                finalFilter = $"?$filter=Supplier eq '{supplier}'";
                response = await _httpSapService.Get<PurchaseOrders>("PurchaseOrder ", finalFilter);
            }
            else
            {
                finalFilter = $"?$filter=Supplier eq '{supplier}' and {filter}";
                response = await _httpSapService.Get<PurchaseOrders>("PurchaseOrder ", finalFilter);
            }

            return new GenericResult<PurchaseOrders>() { Result = response.Status, Data = response.Data, Errors = !string.IsNullOrEmpty(response.Errors) ? new List<string>() { response.Errors } : new List<string>() };
        }
        public async Task<GenericResult<PurchaseOrders>> GetOrdersBySupplierAndFilter(string supplier, OrderFilterModel filter)
        {
            string noOrdenFilter = String.Empty;
            string branchFilter = String.Empty;
         
            string orderTypeFilter = String.Empty; ;
            string creationDateFilter = String.Empty;
            StringBuilder filterSAP = new StringBuilder();
            //filtro por orden
            if (!String.IsNullOrEmpty(filter.NoOrder))
            {
                noOrdenFilter = $"PurchaseOrder eq '{filter.NoOrder}'";
                return await GetOrdersBySupplier(supplier, noOrdenFilter);
            }
            //filtro por sucursal
            StringBuilder branch = new StringBuilder();
            if (filter.Branch != null && filter.Branch.Count > 0)
            {
                foreach (var item in filter.Branch)
                {
                    branch.AppendFormat(" Plant eq '{0}' or", item);
                }
                branch.Remove(branch.Length - 2, 2);
                branchFilter = $"{branch}";
                if (filter.Branch.Count > 1)
                    branchFilter = $"({branch})";
            }           
            // Fix: EndDate debe incluir todo el día (23:59:59) para capturar OCs creadas durante el día
            // SAP usa Greenwich/UTC time, por lo que convertimos EndDate a UTC para cubrir el día completo en zona horaria local
            var endDateUtc = Convert.ToDateTime(filter.EndDate).Date.AddDays(1).AddSeconds(-1).ToUniversalTime();
            creationDateFilter = $"CreationDate ge datetime'{Convert.ToDateTime(filter.StartDate).Date.ToString("yyyy-MM-ddTHH:mm:ss")}' and CreationDate le datetime'{endDateUtc.ToString("yyyy-MM-ddTHH:mm:ss")}'";

            //filtro por proveedor
            if (!String.IsNullOrEmpty(noOrdenFilter))
                filterSAP.Append(noOrdenFilter);
            if (!String.IsNullOrEmpty(branchFilter))
                filterSAP.AppendFormat("{0}{1}", filterSAP.Length > 0? "and ":"", branchFilter);
            if (!String.IsNullOrEmpty(orderTypeFilter))
                filterSAP.AppendFormat("{0}{1}", filterSAP.Length > 0 ? "and " : "", orderTypeFilter);
            if (!String.IsNullOrEmpty(creationDateFilter))
                filterSAP.AppendFormat("{0}{1}", filterSAP.Length > 0 ? "and " : "", creationDateFilter);

            return await GetOrdersBySupplier(supplier, $"{filterSAP}");
        }
        public async Task<GenericResult<PurchaseOrders>>GetOrder(string orderId)
        {
            var result = await GetOrders($"?$filter=PurchaseOrder eq '{orderId}'");
            return result;
        }
         public async Task<GenericResult<PurchaseOrders>>GetOrder(string orderId, string branch)
        {
            return await GetOrders($"?$filter=PurchaseOrder eq '{orderId}' and Plant eq '{branch}'");
        }
        public async Task<GenericResult<PurchaseOrders>>GetOrderDetails(string orderId, string branch)
        {
            var filter = $"?$filter=PurchaseOrder eq '{orderId}' and Plant eq '{branch}'";
            return await GetOrders(filter);
        }
        public async Task<GenericResult<PurchaseOrders>> GetOrderDetails(List<(string, string)> ordersId)
        {
            StringBuilder filter = new StringBuilder();
            foreach(var order in ordersId)
            {
                filter.AppendFormat($"(PurchaseOrder eq '{order.Item1}' and Plant eq '{order.Item2}') or");
            }
            filter.Remove(filter.Length - 2, 2);
            return await GetOrders($"?$filter={filter}");
        }
    }
}

namespace SupplierPortal.HttpSap.Interfaces
{
    /// <summary>
    ///  Representa el servicio para las ordenes de servicios
    /// </summary>
    public interface IPurchaseOrdersService
    {
        /// <summary>
        /// Obtien las ordenes de servicio
        /// </summary>
        /// <returns></returns>
        Task<GenericResult<PurchaseOrders>> GetOrders(string filter);
        Task<GenericResult<PurchaseOrders>> GetOrdersBySupplier(string supplier, string filter);
        Task<GenericResult<PurchaseOrders>> GetOrdersBySupplierAndFilter(string supplier, OrderFilterModel filter);
        Task<GenericResult<PurchaseOrders>> GetOrder(string orderId);
        Task<GenericResult<PurchaseOrders>> GetOrder(string orderId, string branch);
        Task<GenericResult<PurchaseOrders>> GetOrderDetails(string orderId, string branch);
        Task<GenericResult<PurchaseOrders>> GetOrderDetails(List<(string, string)> ordersId);
    }
}

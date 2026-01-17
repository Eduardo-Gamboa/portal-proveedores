namespace SupplierPortal.HttpSap.Interfaces
{
    public interface IGoodReceiptsService
    {
        Task<GenericResult<GoodReceipt>> GetReceipts(string filter);
        Task<GenericResult<GoodReceipt>> GetReceiptDetails(string orderId, string branch);
        Task<GenericResult<GoodReceipt>> GetReceiptDetails(List<(string, string)> ordersId);
    }
}

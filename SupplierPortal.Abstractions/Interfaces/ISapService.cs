namespace SupplierPortal.Abstractions.Interfaces
{
    /// <summary>
    /// Representa el servicio para el manejod de sap
    /// </summary>
    public interface ISapService
    {
        /// <summary>
        /// Obtiene las ordenes de compra
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<SAPOrder>> GetOrders(OrderFilterModel filter);

        Task<SAPOrder> GetOrder(string noOrder, string branch);
        /// <summary>
        /// Gets the order details.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <returns></returns>
        Task<List<SAPOrderDetail>?> GetOrderDetails(string noOrder, string branch);
        /// <summary>
        /// Gets the order details.
        /// </summary>
        /// <param name="orders">The orders.</param>
        /// <returns></returns>
        Task<List<SAPReceiptDetail>> GetOrderDetailsComparisonData(List<SAPOrder> orders, string tipoOrden);
        /// <summary>
        /// Gets the order details reject.
        /// </summary>
        /// <param name="noOrder">The no order.</param>
        /// <returns></returns>
        Task<List<SAPOrderDetail>> GetOrderDetailsReject(string noOrder, string branch, string? status, string tipoOrden);
        /// <summary>
        /// Gets the business partner.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
        Task<List<SAPBusinessPartner>?> GetBusinessPartner(string filter);
        /// <summary>
        /// Gets the business partner by identifier.
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns></returns>
        Task<List<SAPBusinessPartner>?> GetBusinessPartnerById(string Id);
        /// <summary>
        /// Gets the type of the business partner by.
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns></returns>
        Task<List<SAPBusinessPartner>?> GetBusinessPartnerByType(string Id);
        /// <summary>
        /// Gets the business partner employees.
        /// </summary>
        /// <returns></returns>
        Task<List<SAPBusinessPartner>?> GetBusinessPartnerEmployees();
        /// <summary>
        /// Gets the business partner suppliners.
        /// </summary>
        /// <returns></returns>
        Task<List<SAPBusinessPartner>?> GetBusinessPartnerSuppliners();
        /// <summary>
        /// Gets the business partner enabled employees.
        /// </summary>
        /// <returns></returns>
        Task<List<SAPBusinessPartner>?> GetBusinessPartnerEnabledEmployees();
        /// <summary>
        /// Gets the business partner enabled supliners.
        /// </summary>
        /// <returns></returns>
        Task<List<SAPBusinessPartner>?> GetBusinessPartnerEnabledSupliners();
        /// <summary>
        /// Sends the sap invoice.
        /// </summary>
        /// <returns></returns>
        Task<GenericResponse> SendSapInvoice(InvoiceResponse dataInvoice, List<Producto> products);
        /// <summary>
        /// Gets the invoices.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
        Task<List<SAPInvoice>> GetInvoices(InvoicesFilterModel filter);
        /// <summary>
        /// Gets the payment invoices.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
        Task<List<SAPPayment>> GetPaymentInvoices(PaymentsInvoicesFilterModel filter);
        /// <summary>
        /// Gets the payment invoices.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns></returns>
        Task<SAPPayment?> GetPaymentInvoices(string documentId);
        /// <summary>
        /// Gets the invoices references.
        /// </summary>
        /// <param name="uuid">The UUID.</param>
        /// <returns></returns>
        Task<List<SAPInvoice>> GetInvoicesReferences(string uuid);

        /// <summary>
        /// Obtiene una factura y la mapea a SAPInvoice.
        /// </summary>
        /// <param name="uuid"></param>
        /// <returns></returns>
        Task<List<SAPInvoice>> GetInvoice(string uuid);

        /// <summary>
        /// Obtiene los pagos de una factura dada.
        /// </summary>
        /// <param name="invoice"></param>
        /// <returns></returns>
        Task<List<InvoicePaymentDetail>> GetInvoicePayments(SAPInvoice invoice);
    }
}

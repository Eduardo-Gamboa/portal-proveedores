namespace SupplierPortal.HttpSap.Interfaces
{
    public interface IMIROServices
    {
        /// <summary>
        /// Sets the invoice.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        Task<GenericResult<MIROResponse>> SetInvoice(MIRORequest request);
        /// <summary>
        /// Gets the supplier invoice.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetSupplierInvoice(string id);
        /// <summary>
        /// Gets the invoice.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetInvoice(string id);
        /// <summary>
        /// Gets the invoice references.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetInvoiceReferences(string id);
        /// <summary>
        /// Gets the invoices by supplier and filter.
        /// </summary>
        /// <param name="supplier">The supplier.</param>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
        Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetInvoicesBySupplierAndFilter(string supplier, InvoicesFilterModel filter);
        /// <summary>
        /// Gets the invoices.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
        Task<GenericResult<GetMIROSupplierInvoicesResponse>> GetInvoices(string filter);
        
    }
}

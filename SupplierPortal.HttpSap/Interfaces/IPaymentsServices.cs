namespace SupplierPortal.HttpSap.Interfaces
{
     public interface IPaymentsServices
     {
          /// <summary>
          /// Gets the payments.
          /// </summary>
          /// <param name="filter">The filter.</param>
          /// <returns></returns>
          Task<GenericResult<Payments>> GetPayments(string filter);
          /// <summary>
          /// Gets the payments by supplier and filter.
          /// </summary>
          /// <param name="supplier">The supplier.</param>
          /// <param name="filter">The filter.</param>
          /// <returns></returns>
          Task<GenericResult<Payments>> GetPaymentsBySupplierAndFilter(string supplier, string filter);
          /// <summary>
          /// Gets the payments by supplier and filter.
          /// </summary>
          /// <param name="supplier">The supplier.</param>
          /// <param name="filter">The filter.</param>
          /// <returns></returns>
          Task<GenericResult<Payments>> GetPaymentsBySupplierAndFilter(string supplier, PaymentsInvoicesFilterModel filter);
          /// <summary>
          /// Gets the payments by supplier.
          /// </summary>
          /// <param name="supplier">The supplier.</param>
          /// <param name="documentId">The document identifier.</param>
          /// <returns></returns>
          Task<GenericResult<Payments>> GetPaymentsBySupplier(string supplier, string documentId);
          /// <summary>
          /// Gets the payments by accounting document.
          /// </summary>
          /// <param name="supplier">The supplier.</param>
          /// <param name="clearingAccountingDocument">The clearing accounting document.</param>
          /// <returns></returns>
          Task<GenericResult<Payments>> GetPaymentsByAccountingDocument(string supplier, string clearingAccountingDocument);

          /// <summary>
          /// Regresa los pagos de una factura dada
          /// </summary>
          /// <param name="invoice"></param>
          /// <returns></returns>
          Task<GenericResult<Payments>> GetInvoicePayments(string invoice, string supplier);
     }
}

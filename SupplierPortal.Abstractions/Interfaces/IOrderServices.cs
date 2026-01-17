namespace SupplierPortal.Abstractions.Interfaces
{
    public interface IOrderServices
    {
        /// <summary>
        /// Gets the details orders.
        /// </summary>
        /// <param name="noOrder">The no order.</param>
        /// <returns></returns>
        public Task<List<OrderReject>?> GetOrderDetails(string noOrder, string branch);
        /// <summary>
        /// Saves the order details.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="order">The order.</param>
        /// <param name="details">The details.</param>
        /// <returns></returns>
        public Task<GenericResponse> SaveOrderDetails(string message, SAPOrder order, List<SAPOrderDetail> details);
        /// <summary>
        /// Equates the elements.
        /// </summary>
        /// <param name="factura">The factura.</param>
        /// <param name="orden">The orden.</param>
        /// <returns></returns>
        public Task<List<Producto>?> EquateElements(string factura, string orden);
        /// <summary>
        /// Saves the equate elements.
        /// </summary>
        /// <returns></returns>
        public Task<InvoiceDataResponse> SaveEquateElements(InvoiceResponse dataInvoice, List<Producto> products);
        /// <summary>
        /// Updates the equate elements.
        /// </summary>
        /// <param name="facturaId">The factura identifier.</param>
        /// <param name="supplierInvoice">The supplier invoice.</param>
        /// <param name="dataInvoice">The data invoice.</param>
        /// <returns></returns>
        public Task<GenericResponse> UpdateEquateElements(int facturaId, InvoiceDataResponse invoice, InvoiceResponse dataInvoice);

        /// <summary>
        /// Sends the reject.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="order">The order.</param>
        /// <param name="details">The details.</param>
        /// <returns></returns>
        public Task<GenericResponse> SendReject(string message, SAPOrder order, List<SAPOrderDetail> details);

        /// <summary>
        /// Obtiene las recepciones ya facturadas para una lista de órdenes de compra.
        /// Extrae las claves únicas (NumeroEntrada, EjercicioFiscal, NoPartida) del JSON guardado en gts_pp_Facturas.
        /// Utilizado para filtrar recepciones duplicadas al cargar segundas/terceras facturas.
        /// </summary>
        /// <param name="orderNumbers">Lista de números de orden de compra</param>
        /// <returns>Lista de claves de recepciones ya facturadas</returns>
        public Task<List<InvoicedReceiptKey>> GetInvoicedReceiptsByOrders(List<string> orderNumbers);

    }
}

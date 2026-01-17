namespace SupplierPortal.Abstractions.Models
{
    /// <summary>
    /// DTO para mapear el resultado del stored procedure GTS_PRC_ObtenerRecepcionesFacturadas.
    /// Modelo intermedio entre la base de datos y el dominio.
    /// </summary>
    public class InvoicedReceiptData
    {
        /// <summary>
        /// ID de la factura en la tabla gts_pp_Facturas
        /// </summary>
        public int FacturaId { get; set; }

        /// <summary>
        /// UUID del CFDI
        /// </summary>
        public string UUID { get; set; } = string.Empty;

        /// <summary>
        /// Número de documento de material (del JSON NoOrdenes)
        /// </summary>
        public string NumeroEntrada { get; set; } = string.Empty;

        /// <summary>
        /// Año fiscal (del JSON NoOrdenes)
        /// </summary>
        public string EjercicioFiscal { get; set; } = string.Empty;

        /// <summary>
        /// Número de partida (del JSON NoOrdenes)
        /// </summary>
        public string NoPartida { get; set; } = string.Empty;
    }
}

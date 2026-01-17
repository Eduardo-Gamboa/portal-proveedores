namespace SupplierPortal.Abstractions.Models
{
    /// <summary>
    /// Representa la clave única de una recepción ya facturada.
    /// Utilizada para filtrar recepciones que no deben aparecer en facturas posteriores.
    /// </summary>
    public class InvoicedReceiptKey
    {
        /// <summary>
        /// Número de documento de material de SAP (MaterialDocument)
        /// </summary>
        public string NumeroEntrada { get; set; } = string.Empty;

        /// <summary>
        /// Año fiscal del documento (MaterialDocumentYear)
        /// </summary>
        public string EjercicioFiscal { get; set; } = string.Empty;

        /// <summary>
        /// Número de partida del documento (MaterialDocumentItem)
        /// </summary>
        public string NoPartida { get; set; } = string.Empty;

        /// <summary>
        /// ID de la factura en la BD local (para trazabilidad)
        /// </summary>
        public int FacturaId { get; set; }

        /// <summary>
        /// UUID del CFDI (para auditoría)
        /// </summary>
        public string UUID { get; set; } = string.Empty;

        /// <summary>
        /// Verifica si esta clave coincide con una recepción de SAP
        /// </summary>
        /// <param name="receipt">Detalle de recepción de SAP</param>
        /// <returns>True si la recepción ya fue facturada</returns>
        public bool Matches(SAPReceiptDetail receipt)
        {
            if (receipt == null)
                return false;

            return NumeroEntrada == receipt.NumeroEntrada
                && EjercicioFiscal == receipt.EjercicioFiscal
                && NoPartida == receipt.NoPartida;
        }

        /// <summary>
        /// Representación en string para debugging
        /// </summary>
        public override string ToString()
        {
            return $"NumeroEntrada: {NumeroEntrada}, EjercicioFiscal: {EjercicioFiscal}, NoPartida: {NoPartida}, FacturaId: {FacturaId}";
        }
    }
}

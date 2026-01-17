namespace SupplierPortal.HttpPac.Interfaces
{
    /// <summary>
    ///  Representa el servicio para el pac
    /// </summary>
    public interface IHttpPACClientService
    {

        /// <summary>
        /// Recibe los parámetros para verificar si el comprobante fue Certificado por el SAT
        /// (vigente, cancelado o No encontrado). Devuelve un xml en formato String con el
        /// resultado de la verificación.
        /// </summary>
        /// <param name="uuid">uuid del comprobante</param>
        /// <param name="RFCEmisor">RFC emisor del comprobate</param>
        /// <param name="RFCReceptor">RFC receptor del comprobante</param>
        /// <param name="total">Total del comprobante</param>
        /// <returns></returns>
        public Task<DataResult<T>> VerificaCFDI<T>(string uuid, string RFCEmisor, string RFCReceptor, string total);
        /// <summary>
        /// Función activada por periodos indefinidos de tiempo, con la intención de realizar
        /// pruebas de consumo. El resultado de esta función es idéntica a la función "verificaCFDI",
        /// con la diferencia de la captura de pantalla tiene incluida la leyenda "demostración"
        /// y no consume créditos del corporativo
        /// </summary>
        /// <param name="uuid">uuid del comprobante</param>
        /// <param name="RFCEmisor">RFC emisor del comprobate</param>
        /// <param name="RFCReceptor">RFC receptor del comprobante</param>
        /// <param name="total">Total del comprobante</param>
        /// <returns></returns>
        public Task<DataResult<T>> VerificaCFDIDemo<T>(string uuid, string RFCEmisor, string RFCReceptor, string total);


    }
}

namespace SupplierPortal.HttpSap.Interfaces
{
    /// <summary>
    ///  Representa el servicio para SAP
    /// </summary>
    public interface IHttpSAPClientService
    {
        /// <summary>
        /// Servicio para obtener información
        /// </summary>
        /// <typeparam name="Response">tipo de respuesta.</typeparam>
        /// <typeparam name="Request">tipo de solicitud.</typeparam>
        /// <param name="path">The path.</param>
        /// <returns></returns>
        Task<DataResult<Response>> Get<Response>(string serviceName,string path);
        /// <summary>
        /// Servicio para enviar información
        /// </summary>
        /// <typeparam name="Response">tipo de respuesta.</typeparam>
        /// <typeparam name="Request">tipo de solicitud.</typeparam>
        /// <param name="path">The path.</param>
        /// <returns></returns>
        Task<DataResult<Response>> Post<Response>(string serviceName, string path, string request);

        Task ClearHeader(string name);
        Task AddHeader(string name, string value);
    }
}

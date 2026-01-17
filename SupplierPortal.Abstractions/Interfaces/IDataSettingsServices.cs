namespace SupplierPortal.Abstractions.Interfaces
{
    /// <summary>
    /// Representa el servicio para el manejode las credenciales de los servicios
    /// </summary>
    public interface IDataSettingsServices
    {
        /// <summary>
        /// Obtiene las credenciales de contenedor de archivos.
        /// </summary>
        /// <returns></returns>
        Task<BlobStorageSettings?> GetBlobStorageSettings();
        /// <summary>
        /// Obtiene las credenciales de sap
        /// </summary>
        /// <returns></returns>
        Task<SAPSettings?> GetSAPSettings(string name);
        /// <summary>
        /// Obtiene las credenciales del PAC
        /// </summary>
        /// <returns></returns>
        Task<PACSettings?> GetPACSettings();
        /// <summary>
        /// Obtiene las configuracion del envio de correos
        /// </summary>
        /// <returns></returns>
        Task<EmailSettings?> GetEmailSettings();
        /// <summary>
        /// Obtiene el valor de un parámetro en específico.
        /// </summary>
        /// <param name="name">Nombre del parámetro.</param>
        /// <returns></returns>
        Task<Parameter?> GetParameter(string name);
        /// <summary>
        ///Obtiene el listado de un combo
        /// </summary>
        /// <param name="name">nombre del combo</param>
        /// <returns></returns>
        Task<List<ItemCombo>?> GetCombo(string name);
        /// <summary>
        ///Obtiene el lista de un compra con un filtro adicional
        /// </summary>
        /// <param name="name">nombre del combo</param>
        /// <param name="filter">nombre del filtro</param>
        /// <returns></returns>
        Task<List<ItemCombo>?> GetCombo(string name, string filter);
        /// <summary>
        ///Escribe un mensaje en el log
        /// </summary>
        /// <param name="user">usuario.</param>
        /// <param name="message">mensaje</param>
        /// <returns></returns>
        Task WriteLog(string user,string message);
        /// <summary>
        /// Escribe un mensaje en el log
        /// </summary>
        /// <param name="user">usuario</param>
        /// <param name="message">excepcion</param>
        /// <returns></returns>
        Task WriteLog(string user, Exception message);
        /// <summary>
        /// Writes the log invoice.
        /// </summary>
        /// <param name="user">usuario o proveedor.</param>
        /// <param name="message">mensaje.</param>
        /// <param name="xmlFile">archivo XML.</param>
        /// <param name="isCorrect">es un mensaje correcto</param>
        /// <returns></returns>
        Task WriteLogInvoice(string user, string message, string xmlFile, bool isCorrect);
    }
}

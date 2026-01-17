namespace SupplierPortal.Core.Services
{
    /// <summary>
    /// Implementación del servicio para las configuraciones de los servicios en la base de datos
    /// </summary>
    /// <seealso cref="SupplierPortal.Abstractions.Interfaces.IDataSettingsServices" />
    public class DataSettingsServices : IDataSettingsServices
    {
        readonly IDbConnectContext _dbConnectContext;
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DataSettingsServices"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public DataSettingsServices(IDbConnectContext dbConnectContext)
        {
            this._dbConnectContext = dbConnectContext;
        }
        /// <summary>
        /// Obtiene las configuraciones de almacenamiento de arxhivos
        /// </summary>
        /// <returns></returns>
        public async Task<BlobStorageSettings?> GetBlobStorageSettings()
        {
            spGetBlobStorageSettings storeprocedure = new(_dbConnectContext);
            return await storeprocedure.GetData<BlobStorageSettings>();            
        }
        /// <summary>
        /// Ontiene las configuraciones de correo electronico
        /// </summary>
        /// <returns></returns>
        public async Task<EmailSettings?> GetEmailSettings()
        {
            spGetEmailSettings storeprocedure = new(_dbConnectContext);
            return await storeprocedure.GetData<EmailSettings>();            
        }
        /// <summary>
        /// Obtiene las configuraciones del pac
        /// </summary>
        /// <returns></returns>
        public async Task<PACSettings?> GetPACSettings()
        {
            spGetPACSettings storeprocedure = new(_dbConnectContext); 
            return await storeprocedure.GetData<PACSettings>();           
        }
        /// <summary>
        /// Obtiene el valor de los parametros
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns></returns>
        public async Task<Parameter?> GetParameter(string name)
        {
            spGetParameters storeprocedure = new(_dbConnectContext)
            {
                Name = name
            };
            return await storeprocedure.GetData<Parameter>();
        }
        /// <summary>
        /// Obtiene el listado de valores para un combo en específico
        /// </summary>
        /// <param name="name">Nombre del combo.</param>
        /// <returns></returns>
        public async Task<List<ItemCombo>?> GetCombo(string name)
        {
            spGetCatalog storeprocedure = new(_dbConnectContext)
            {
                Name = name
            };
            return await storeprocedure.GetList<ItemCombo>();
        }
        public async Task<List<ItemCombo>?> GetCombo(string name, string filter)
        {
            spGetCatalog storeprocedure = new(_dbConnectContext)
            {
                Name = name,
                Filter = filter
            };
            return await storeprocedure.GetList<ItemCombo>();
        }
        /// <summary>
        /// Obtiene las configuraciones de sap
        /// </summary>
        /// <returns></returns>
        public async Task<SAPSettings?> GetSAPSettings(string name)
        {
            spGetSAPSettings storeprocedure = new(_dbConnectContext)
            {
                Name = name
            };
            return await storeprocedure.GetData<SAPSettings>();           
        }

        public async Task WriteLog(string user, string message)
        {
            spSetLog storeprocedure = new(_dbConnectContext)
            {
                User = user,
                Message = message
            };
            storeprocedure.Execute<dynamic>();
        }
        public async Task WriteLogInvoice(string user, string message, string xmlFile, bool isCorrect)
        {
            spSetLogInvoice storeprocedure = new(_dbConnectContext)
            {
                User = user == null ? String.Empty : user,
                Message = message,
                XmlFile = xmlFile,
                IsCorrect = isCorrect
            };
            storeprocedure.Execute<dynamic>();
        }

        public async Task WriteLog(string user, Exception message)
        {
            await WriteLog(user, message.ToString());
        }
    }
}

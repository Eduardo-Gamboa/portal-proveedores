namespace SupplierPortal.Core.Repository
{
    /// <summary>
    /// Clase para recuperar las configuraciones del blobstorages
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    internal class spGetBlobStorageSettings : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetBlobStorageSettings"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetBlobStorageSettings(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "spBlobStorageSettings";
            Owner = "dbo";
        }

    }
}

namespace SupplierPortal.Core.Repository
{
    /// <summary>
    ///  Clase para recuperar las configuraciones del Email
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    internal class spGetEmailSettings : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetEmailSettings"/> 
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetEmailSettings(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerConfiguracionEmail";
            Owner = "dbo";
        }
      
    }
}

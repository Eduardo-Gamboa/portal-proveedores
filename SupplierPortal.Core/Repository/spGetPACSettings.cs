namespace SupplierPortal.Core.Repository
{
    /// <summary>
    ///  Clase para el manejo de procedimientos almancenados
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    internal class spGetPACSettings : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetPACSettings"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetPACSettings(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerConfiguracionPac";
            Owner = "dbo";
        }
      
    }
}

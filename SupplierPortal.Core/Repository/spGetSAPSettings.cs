namespace SupplierPortal.Core.Repository
{
    /// <summary>
    ///  Clase para ontener las congiruaciones de SAP
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    internal class spGetSAPSettings : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetSAPSettings"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetSAPSettings(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerConfiguracionSAP";
            Owner = "dbo";
        }
        /// <summary>
        /// Nombre de la api a utilizar
        /// </summary>        
        public string Name
        {
            get => GetPropertyValue<string>("Name");
            set => SetPropertyValue<string>("Name", value);
        }
    }
}

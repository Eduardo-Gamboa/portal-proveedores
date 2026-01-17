namespace SupplierPortal.Core.Repository
{
    /// <summary>
    /// Clase para recuperar los valores de los combos o catálogos
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    internal class spGetCatalog : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetParameters"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetCatalog(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerCatalogo";
            Owner = "dbo";
        }
        /// <summary>
        /// Nombre del catálogo
        /// </summary>      
        public string Name
        {
            get => GetPropertyValue<string>("Nombre");
            set => SetPropertyValue<string>("Nombre", value);
        }
        public string Filter
        {
            get => GetPropertyValue<string>("Filter");
            set => SetPropertyValue<string>("Filter", value);
        }
    }
}

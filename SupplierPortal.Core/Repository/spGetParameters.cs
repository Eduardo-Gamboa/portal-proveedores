namespace SupplierPortal.Core.Repository
{
    /// <summary>
    /// Clase para recuperar el valor de un parámetro
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    internal class spGetParameters : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetParameters"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetParameters(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerParametro";
            Owner = "dbo";
        }
        /// <summary>
        /// Nombre del parámetro
        /// </summary>      
        public string Name
        {
            get => GetPropertyValue<string>("Valor");
            set => SetPropertyValue<string>("Valor", value);
        }
    }
}

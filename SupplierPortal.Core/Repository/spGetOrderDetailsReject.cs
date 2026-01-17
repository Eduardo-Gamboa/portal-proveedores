namespace SupplierPortal.Core.Repository
{
    /// <summary>
    /// Clase para recuperar el cuerpo de las ordenes rechazadas
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    public class spGetOrderDetailsReject : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetOrderDetailsReject"/> 
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetOrderDetailsReject(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerElementosRechazoOC";
            Owner = "dbo";
        }
        /// <summary>
        /// No orden
        /// </summary>
        public string NoOrden
        {
            get => GetPropertyValue<string>("NoOrden");
            set => SetPropertyValue<string>("NoOrden", value);
        }
      
    }
}

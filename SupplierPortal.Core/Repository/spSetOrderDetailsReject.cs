namespace SupplierPortal.Core.Repository
{
    /// <summary>
    /// Clase para almancenar los objetos rechazados de la orden de compra
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    public class spSetOrderDetailsReject : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetOrderDetailsReject"/> 
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spSetOrderDetailsReject(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_GuadarElementosRechazoOC";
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
        /// <summary>
        /// Json del encabezado
        /// </summary>
        public string JsonOrden
        {
            get => GetPropertyValue<string>("JsonOrden");
            set => SetPropertyValue<string>("JsonOrden", value);
        }
        /// <summary>
        /// Json del detalle rechazado
        /// </summary>
        public string JsonDetalle
        {
            get => GetPropertyValue<string>("JsonDetalle");
            set => SetPropertyValue<string>("JsonDetalle", value);
        }
    }
}

namespace SupplierPortal.Core.Repository
{
    public class spFilterPurchaseOrderSAP : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spFilterSapUsers"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spFilterPurchaseOrderSAP(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_FiltrarOrdenesCompraSAP";
            Owner = "dbo";
        }

        public string Orders
        {
            get => GetPropertyValue<string>("json");
            set => SetPropertyValue<string>("json", value);
        }        

    }
}

namespace SupplierPortal.Core.Repository
{
    /// <summary>
    /// Clase para recuperar las recepciones ya facturadas de una orden de compra.
    /// Extrae información del JSON guardado en gts_pp_Facturas para filtrar recepciones duplicadas.
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    public class spGetInvoicedReceipts : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetInvoicedReceipts"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetInvoicedReceipts(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerRecepcionesFacturadas";
            Owner = "dbo";
        }

        /// <summary>
        /// Número de orden de compra para filtrar recepciones ya facturadas
        /// </summary>
        public string NoOrden
        {
            get => GetPropertyValue<string>("NoOrden");
            set => SetPropertyValue<string>("NoOrden", value);
        }
    }
}

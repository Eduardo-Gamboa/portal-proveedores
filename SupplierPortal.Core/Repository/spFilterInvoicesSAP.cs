namespace SupplierPortal.Core.Repository
{
    public class spFilterInvoicesSAP : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spFilterInvoicesSAP"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spFilterInvoicesSAP(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_FiltrarFacturasSAP";
            Owner = "dbo";
        }

        public string Invoices
        {
            get => GetPropertyValue<string>("json");
            set => SetPropertyValue<string>("json", value);
        }

    }
}

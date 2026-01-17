namespace SupplierPortal.Core.Repository
{
    public class spSetLogInvoiceData : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spSetLogInvoiceData"/> 
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spSetLogInvoiceData(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_GuardarFacturaBitacora";
            Owner = "dbo";
        }
        public int FacturaId
        {
            get => GetPropertyValue<int>("FacturaId");
            set => SetPropertyValue<int>("FacturaId", value);
        }
        public string Request
        {
            get => GetPropertyValue<string>("Request");
            set => SetPropertyValue<string>("Request", value);
        }
        public string Response
        {
            get => GetPropertyValue<string>("Response");
            set => SetPropertyValue<string>("Response", value);
        }
    }
}

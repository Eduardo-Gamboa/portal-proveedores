namespace SupplierPortal.Core.Repository
{
    public class setSetUpdateInvoiceData : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="setSetUpdateInvoiceData"/> 
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public setSetUpdateInvoiceData(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ActualizarFactura";
            Owner = "dbo";
        }
       
        /// <summary>
        /// UUID
        /// </summary>
        public int FacturaId
        {
            get => GetPropertyValue<int>("Id");
            set => SetPropertyValue<int>("Id", value);
        }
        /// <summary>
        /// DocumentId
        /// </summary>
        public string DocumentId
        {
            get => GetPropertyValue<string>("DocumentoIdSAP");
            set => SetPropertyValue<string>("DocumentoIdSAP", value);
        }
        public int Year
        {
            get => GetPropertyValue<int>("Year");
            set => SetPropertyValue<int>("Year", value);
        }
        public string RutaXml
        {
            get => GetPropertyValue<string>("RutaXml");
            set => SetPropertyValue<string>("RutaXml", value);
        }
        public string RutaPdf
        {
            get => GetPropertyValue<string>("RutaPdf");
            set => SetPropertyValue<string>("RutaPdf", value);
        }
    }
}

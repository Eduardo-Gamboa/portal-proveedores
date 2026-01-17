namespace SupplierPortal.Core.Repository
{
    internal class spSetLogInvoice : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spSetLog"/> 
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spSetLogInvoice(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_GuadarLogFactura";
            Owner = "dbo";
        }
        public string User
        {
            get => GetPropertyValue<string>("ProveedorId");
            set => SetPropertyValue<string>("ProveedorId", value);
        }
        public string Message
        {
            get => GetPropertyValue<string>("Mensaje");
            set => SetPropertyValue<string>("Mensaje", value);
        }
        public string XmlFile
        {
            get => GetPropertyValue<string>("XmlArchivo");
            set => SetPropertyValue<string>("XmlArchivo", value);
        }
        public bool IsCorrect
        {
            get => GetPropertyValue<bool>("Correcto");
            set => SetPropertyValue<bool>("Correcto", value);
        }

    }
}

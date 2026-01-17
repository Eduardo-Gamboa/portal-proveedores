namespace SupplierPortal.Core.Repository
{
    internal class spSetLog : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spSetLog"/> 
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spSetLog(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_GuadarLog";
            Owner = "dbo";
        }
        /// <summary>
        /// No orden
        /// </summary>
        public string User
        {
            get => GetPropertyValue<string>("Usuario");
            set => SetPropertyValue<string>("Usuario", value);
        }
        /// <summary>
        /// Json del encabezado
        /// </summary>
        public string Message
        {
            get => GetPropertyValue<string>("Mensaje");
            set => SetPropertyValue<string>("Mensaje", value);
        }               
    }
}

namespace SupplierPortal.Core.Repository
{
    /// <summary>
    /// Clase para hacer el proceso de selección automática 
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    internal class spGetProcesoComparacion : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetPACSettings"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetProcesoComparacion(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ProcesoComparacion";
            Owner = "dbo";
        }
        /// <summary>
        /// Json de los conceptos de la factura
        /// </summary>       
        public string Factura
        {
            get => GetPropertyValue<string>("jsonFactura");
            set => SetPropertyValue<string>("jsonFactura", value);
        }
        /// <summary>
        /// Json de los objetos de la recepcion de las ordenes de compra
        /// </summary>
        public string Orden
        {
            get => GetPropertyValue<string>("jsonOrden");
            set => SetPropertyValue<string>("jsonOrden", value);
        }
    }
}

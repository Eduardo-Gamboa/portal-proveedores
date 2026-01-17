namespace SupplierPortal.Core.Repository
{
    internal class spObtenerNotificaciones :StoreProcedure
    {
        public spObtenerNotificaciones(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerNotificaciones";
            Owner = "dbo";
        }
    }
}

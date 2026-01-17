namespace SupplierPortal.Core.Services
{
    public class SidebarServices : ISidebarServices
    {
        readonly IDbConnectContext _dbConnectContext;

        public SidebarServices(IDbConnectContext dbConnectContext)
        {
            this._dbConnectContext = dbConnectContext;
        }

        public async Task<List<Sidebar>> ObtenerSidebar(int UsuarioId)
        {
            spGetSidebar sidebar = new spGetSidebar(_dbConnectContext)
            {
                UsuarioId = UsuarioId
            };
            var response = await sidebar.GetList<Sidebar>();
            if (response == null)
            {
                return new List<Sidebar>();
            }
            return response;
        }
        public async Task<List<Proveedores>> ObtenerProveedores()
        {
            spGetProviders ProveedoresList = new spGetProviders(_dbConnectContext);
            var response = await ProveedoresList.GetList<Proveedores>();
            if (response == null)
            {
                return new List<Proveedores>();
            }
            return response;
        }
    }
}

namespace SupplierPortal.Abstractions.Interfaces
{
    public interface ISidebarServices
    {
        public Task<List<Sidebar>> ObtenerSidebar(int UsuarioId);
        public Task<List<Proveedores>> ObtenerProveedores();
    }
}

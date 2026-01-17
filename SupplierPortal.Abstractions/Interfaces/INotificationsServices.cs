namespace SupplierPortal.Abstractions.Interfaces
{
    public interface INotificationsServices
    {
        public Task<List<Notifications>> ObtenerNotificaciones();
    }
}

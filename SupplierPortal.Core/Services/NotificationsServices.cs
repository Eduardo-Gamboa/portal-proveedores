namespace SupplierPortal.Core.Services
{
    public class NotificationsServices : INotificationsServices
    {
        readonly IDbConnectContext _dbConnectContext;
        private readonly IDataSettingsServices _settings;

        public NotificationsServices(IDbConnectContext dbConnectContext, IDataSettingsServices settings)
        {
            this._dbConnectContext = dbConnectContext;
            _settings = settings;
        }

        public async Task<List<Notifications>> ObtenerNotificaciones()
        {
            spObtenerNotificaciones notificaciones = new(_dbConnectContext);
            var response = await notificaciones.GetList<Notifications>();
            if (response == null )
            {
                if (notificaciones.ExistErrors())
                   await _settings.WriteLog("",$"Error al recuperar notificacioness: {notificaciones.GetErrors()}");
                return new List<Notifications>();
            }
            return response;
        }
    }
}

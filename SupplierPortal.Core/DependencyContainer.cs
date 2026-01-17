namespace SupplierPortal.Core
{
    /// <summary>
    /// Clase para contendor de los servicios del proyecto
    /// </summary>
    public static class DependencyContainer
    {

        /// <summary>
        /// Servicios para la regla del negocio
        /// </summary>
        /// <param name="services">Colección de servicios</param>
        /// <returns></returns>
        public static IServiceCollection AddCoreServices(this IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddTransient<IDataSettingsServices, DataSettingsServices>();
            services.AddTransient<IAccountService, AccountService>();
            services.AddTransient<ISapService, SAPService>();
            services.AddTransient<IOrderServices, OrderServices>();
            services.AddTransient<IPaymentsService, PaymentsService>();
            services.AddTransient<IFileServices, FileServices>();
            services.AddTransient<INotificationsServices, NotificationsServices>();
            services.AddTransient<ISidebarServices, SidebarServices>();
            services.AddScoped<LoginBinnacleService>();
            services.AddAuthenticationCore();
            return services;
        }
    }
}

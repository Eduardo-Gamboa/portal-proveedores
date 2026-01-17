namespace SupplierPortal.HttpPac
{
    /// <summary>
    /// Clase para contendor de los servicios del proyecto
    /// </summary>
    public static class DependencyContainer
    {
        /// <summary>
        /// Servicios para el PAC
        /// </summary>
       /// <param name="services">Colección de servicios</param>
        /// <returns></returns>
        public static IServiceCollection AddPacService(this IServiceCollection services)
        {
            services.TryAddScoped<IHttpPACClientService, HttpPACClientService>();
            services.TryAddScoped<IPacServices, PacServices>();
            return services;
        }
    }
}

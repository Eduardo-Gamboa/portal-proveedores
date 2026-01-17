using Microsoft.Extensions.DependencyInjection.Extensions;

namespace SupplierPortal.ProviderData
{
    /// <summary>
    /// Clase para contendor de los servicios del proyecto
    /// </summary>
    public static class DependencyContainer
    {
        /// <summary>
        /// Servicios del proveedor de datos
        /// </summary>
       /// <param name="services">Colección de servicios</param>
        /// <returns></returns>
        public static IServiceCollection AddProviderDataService(this IServiceCollection services)
        {
            services.TryAddScoped<IDbConnectContext, DbConnectContext>();            
            return services;
        }
    }
}

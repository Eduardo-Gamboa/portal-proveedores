
namespace SupplierPortal.BlobStorages
{
    /// <summary>
    /// Clase para contendor de los servicios del proyecto
    /// </summary>
    public static class DependencyContainer
    {
        /// <summary>
        /// Servicios para almacenar archivos
        /// </summary>
        /// <param name="services">Colección de servicios</param>
        /// <returns></returns>
        public static IServiceCollection AddBlobStoragesService(this IServiceCollection services)
        {
            services.TryAddScoped<IBlobStorageServices, BlobStorageServices>();
            return services;
        }
    }
}

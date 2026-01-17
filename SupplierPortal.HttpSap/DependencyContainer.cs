namespace SupplierPortal.HttpSap
{
    /// <summary>
    /// Clase para contendor de los servicios del proyecto
    /// </summary>
    public static class DependencyContainer
    {
        /// <summary>
        /// Servicios de sap
        /// </summary>
       /// <param name="services">Colección de servicios</param>
        /// <returns></returns>
        public static IServiceCollection AddSapServices(this IServiceCollection services)
        {
            services.AddScoped<IHttpSAPClientService, HttpSAPClientService>();
            services.AddScoped<IPurchaseOrdersService, PurchaseOrdersService>();
            services.AddScoped<IBusinessPartnerServices, BusinessPartnerServices>();
            services.AddScoped<IGoodReceiptsService, GoodReceiptsService>();
            services.AddScoped<IMIROServices, MIROServices>();
            services.AddScoped<IPaymentsServices, PaymentsServices>();
            return services;
        }
    }
}

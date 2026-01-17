namespace SupplierPortal.Email
{
    /// <summary>
    /// Clase para contendor de los servicios del proyecto
    /// </summary>
    public static class DependencyContainer
    {
        /// <summary>
        /// Servicios para envio de correo
        /// </summary>
       /// <param name="services">Colección de servicios</param>
        /// <returns></returns>
        public static IServiceCollection AddEmailService(this IServiceCollection services)
        {
            services.AddTransient<IMimeKitService, MimeKitService>();
            services.AddTransient<IMimeMessageFactory, MimeMessageFactory>();
            services.AddTransient<IEmailService, SmtpService>();
            services.AddScoped<TemplateRendererService>();
            return services;
        }
    }
}

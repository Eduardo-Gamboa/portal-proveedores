using SupplierPortal.Core.Services;

namespace SupplierPortal
{
    /// <summary>
    /// Clase para contendor de los servicios del proyecto
    /// </summary>
    public static class DependencyContainer
    {
        
        /// <summary>
        /// Servicios radzen
        /// </summary>
        /// <param name="services">Colección de servicios</param>
        /// <returns></returns>
        public static IServiceCollection AddRadzenServices(this IServiceCollection services)
        {
            services.AddScoped<DialogService>();
            services.AddScoped<NotificationService>();
            services.AddScoped<TooltipService>();
            services.AddScoped<ContextMenuService>();            
            services.AddScoped<AppStateService>();
            return services;
        }
        /// <summary>
        /// Servicios razor
        /// </summary>
        /// <param name="services">Colección de servicios</param>
        /// <returns></returns>
        public static IServiceCollection AddRazorServices(this IServiceCollection services)
        {
            services.AddRazorComponents()
                .AddInteractiveServerComponents().AddHubOptions(options => options.MaximumReceiveMessageSize = 10 * 1024 * 1024)
                .AddCircuitOptions(options => { options.DetailedErrors = true; });
            services.AddRazorPages();
            services.AddServerSideBlazor().AddHubOptions(o => { o.MaximumReceiveMessageSize = 10 * 1024 * 1024; });
            services.AddRadzenComponents();
            return services;
        }
        /// <summary>
        ///Servicios de base de datos
        /// </summary>
        /// <param name="services">Colección de servicios</param>
        /// <returns></returns>
        public static IServiceCollection AddDataBase(this IServiceCollection services)
        {
            services.AddProviderDataService();
            return services;
        }
        /// <summary>
        /// Servicios adicionales
        /// </summary>
        /// <param name="services">Colección de servicios</param>
        /// <returns></returns>
        public static IServiceCollection AddAditionalServices(this IServiceCollection services, WebApplicationBuilder builder)
        {
            services.AddAuthentication("CustomCookieAuth")
            .AddCookie("CustomCookieAuth", options =>
            {
                options.Cookie.Name = "AuthCookie";
                options.Cookie.SameSite = SameSiteMode.Lax;  // Permitir la cookie en navegación cruzada
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;  // Solo enviar en HTTPS
                options.LoginPath = "/login";
                options.AccessDeniedPath = "/Forbidden";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
            });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("AuthenticatedUser", policy =>
                {
                    policy.RequireAuthenticatedUser();
                });
            });

            services.AddControllers();
            services.AddHttpContextAccessor();
            services.AddHttpClient();
            services.AddLocalization();
            services.AddHttpContextAccessor();
            var baseAddress = builder.Configuration["ApiBaseAddress"] ?? "https://localhost:7282/"; 
            //Agregamos el cambio de validacion de certificado para q irnore y se puedan concretas las peticiones
            services.AddSingleton(new HttpClient(new HttpClientHandler
                                            {
                                                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                                            })
            {
                BaseAddress = new Uri(baseAddress)
            });
            return services;
        }
    }
}

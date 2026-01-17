using Microsoft.AspNetCore.Components.Authorization;
using System.Reflection;

namespace SupplierPortal.Components.Layout
{
    /// <summary>
    /// Representa la clase para las operaciones del lado del servidor
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Components.LayoutComponentBase" />
    public partial class LoginLayout : LayoutComponentBase
    {
        protected string version;

        [Inject]
        protected IJSRuntime JSRuntime { get; set; }

        [Inject]
        protected NavigationManager NavigationManager { get; set; }

        [Inject]
        protected DialogService DialogService { get; set; }

        [Inject]
        protected TooltipService TooltipService { get; set; }

        [Inject]
        protected ContextMenuService ContextMenuService { get; set; }

        [Inject]
        protected NotificationService NotificationService { get; set; }

        public LoginLayout()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var fullVersion = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            // Cortar si tiene metadata después del '+'
            if (!string.IsNullOrEmpty(fullVersion))
            {
                var parts = fullVersion.Split('+');
                version = $"v{parts[0]}"; // Solo "1.0.0"
            }
        }

        /// <summary>
        /// Ocurre cuando termina de inicalizarse el componente.
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            if (authState.User.Identity != null && authState.User.Identity.IsAuthenticated)
            {
                // Si el usuario ya está autenticado, redirigir al Home
                Navigation.NavigateTo("/", forceLoad: true);
            }
        }
    }
}

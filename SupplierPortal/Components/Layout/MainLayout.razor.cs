

using Microsoft.Extensions.Logging;
using SupplierPortal.Abstractions.Models;
using System.Reflection;
using System.Security.Claims;
using static SupplierPortal.Components.Layout.Components.Breadcrumb;

namespace SupplierPortal.Components.Layout
{
    /// <summary>
    /// Representa la clase para las operaciones del lado del servidor
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Components.LayoutComponentBase" />
    public partial class MainLayout
    {
        protected bool showSidebar = true;
        protected bool showProfileMenu = false;
        protected User? user;
        protected string version;

        [Inject]
        protected IJSRuntime JSRuntime { get; set; }

        public List<BreadcrumbItem> PageBreadcrumbs { get; set; }

        [CascadingParameter]
        public SelectedProvider SelectedProvider { get; set; } = new();

        private string selectedTitle = "Inicio";

        public MainLayout()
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
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await JSRuntime.InvokeVoidAsync("addSessionExpiredListener", DotNetObjectReference.Create(this));
            }
        }
        public void SetSelectedTitle(string title)
        {
            selectedTitle = title;
            StateHasChanged();
        }
        public void UpdateSelectedProvider(SelectedProvider newProvider)
        {
            SelectedProvider = newProvider;
            StateHasChanged();
        }
        /// <summary>
        /// Método invocado cuando el componente está listo para iniciarse, habiendo recibido su
        /// parámetros iniciales de su padre en el árbol de renderizado.
        /// </summary>
        protected override async void OnInitialized()
        {
            user = await AccountService.GetUser();
            if (user is not null && user.ContraseñaExpirada)
            {
                Navigation.NavigateTo("/update-password");
            }
            else
            {
                PageBreadcrumbs = new List<BreadcrumbItem>();
                base.OnInitialized();
            }
        }

        /// <summary>
        /// Abre o cierra el sidebar.
        /// </summary>
        protected void ToggleSidebar()
        {
            showSidebar = !showSidebar;
        }

        /// <summary>
        /// Abre o cierra el menu de perfil.
        /// </summary>
        [JSInvokable]
        public async void ToggleProfileMenu()
        {
            showProfileMenu = !showProfileMenu;
            StateHasChanged();
            if (showProfileMenu)
            {
                await JSRuntime.InvokeVoidAsync("registerOutsideClick",
                DotNetObjectReference.Create(this), "profileMenuContainer");
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("unregisterOutsideClick",
                DotNetObjectReference.Create(this), "profileMenuContainer");
            }
        }

        /// <summary>
        /// Obtiene la clase de visibilidad (CSS) del menu de perfil.
        /// </summary>
        /// <returns></returns>
        protected string GetProfileMenuVisibilityClass()
        {
            return showProfileMenu ? "" : "hidden-custom";
        }

        /// <summary>
        /// Invoca el Web API para cerrar la sesion.
        /// </summary>
        /// <param name="arguments">The arguments.</param>
        private async Task OnLogout()
        {
            try
            {
                var result = await JSRuntime.InvokeAsync<dynamic>("logout");
                if (result is not null)
                {
                    await JSRuntime.InvokeVoidAsync("localStorage.setItem", "sessionExpired", DateTime.Now.ToString());
                    Navigation.NavigateTo("/login", forceLoad: true);
                }
                else
                {
                    throw new Exception("Error desconocido de javascript al cerrar sesión");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error no controlado al iniciar sesion: " + ex.Message);
            }
        }

        [JSInvokable]
        public async Task HandleSessionExpired()
        {
            // Redirige al login cuando se detecte la expiración de la sesión
            await JSRuntime.InvokeVoidAsync("localStorage.removeItem", "sessionExpired");
            Navigation.NavigateTo("/login", true);
        }
    }
}


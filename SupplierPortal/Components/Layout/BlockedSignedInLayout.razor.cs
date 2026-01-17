using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using SupplierPortal.Core.Services;

namespace SupplierPortal.Components.Layout
{
    partial class BlockedSignedInLayout
    {

        protected bool showProfileMenu = false;
        protected User? user;

        [Inject]
        protected IJSRuntime JSRuntime { get; set; }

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
        /// Método invocado cuando el componente está listo para iniciarse, habiendo recibido su
        /// parámetros iniciales de su padre en el árbol de renderizado.
        /// </summary>
        protected override async void OnInitialized()
        {
            user = await AccountService.GetUser();
            base.OnInitialized();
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
    }
}

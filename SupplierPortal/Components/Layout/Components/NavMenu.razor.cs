using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace SupplierPortal.Components.Layout.Components
{
    public partial class NavMenu : ComponentBase
    {
        public List<Sidebar> sidebarObj { get; set; } = new List<Sidebar>();

        [CascadingParameter]
        public SelectedProvider SelectedProvider { get; set; }

        [CascadingParameter]
        public MainLayout MainLayout { get; set; }

    protected User? userRol;

        protected override async Task OnInitializedAsync()
        {
            userRol = await AccountService.GetUser();

            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            var usuarioIdClaim = user?.FindFirst(claim => claim.Type == ClaimTypes.NameIdentifier);

            if (usuarioIdClaim != null)
            {
                int usuarioId = int.Parse(usuarioIdClaim.Value);
                sidebarObj = await sidebarList.ObtenerSidebar(usuarioId);
            }

            await base.OnInitializedAsync();
        }

        private async Task HandleProveedorChanged(SelectedProvider newProvider)
        {
            SelectedProvider.Id = newProvider.Id;
            SelectedProvider.Nombre = newProvider.Nombre;
            SelectedProvider.NombreCodigo = newProvider.NombreCodigo;
            SelectedProvider.Usuario = newProvider.Usuario;
            await Task.CompletedTask;
        }

        public async Task OnLogout()
        {
            try
            {
                var result = await js.InvokeAsync<object>("logout");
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
                Console.WriteLine("Error no controlado al cerrar sesión: " + ex.Message);
            }
        }
    }
}

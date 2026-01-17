using SupplierPortal.Abstractions.Models;

namespace SupplierPortal.Components.Pages
{
    /// <summary>
    /// Representa la clase para las operaciones del lado del servidor
    /// para iniciar sesión
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Components.ComponentBase" />
    public partial class Login
    {
        /// <summary>
        /// Objeto que contiene las credenciales ingresadas por el usuario.
        /// </summary>
        private LoginModel loginModel { get; set; } = new LoginModel();

        /// <summary>
        /// Propiedad que contiene un mensaje de error
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// Se llama cuando [inicia sesión].
        /// </summary>
        /// <param name="arguments">The arguments.</param>
        private async Task OnLogin()
        {
            try
            {
                if (loginModel.IsInvalid)
                {
                    ErrorMessage = "Los campos Usuario y Contraseña son requeridos";
                }
                else
                {
                    var result = await JS.InvokeAsync<ValidateUserHttpResponse>("loginUser", loginModel);
                    if (result is not null && result.Authorized)
                    {
                        Navigation.NavigateTo("/", forceLoad: true);
                    }
                    else
                    {
                        ErrorMessage = result?.Message ?? "Error desconocido";
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error no controlado al iniciar sesion: " + ex.Message);
                ErrorMessage = "Error no controlado";
            }
        }

        protected void OnForgotPassword()
        {
            Navigation.NavigateTo("/forgot-password");
        }
    }
}

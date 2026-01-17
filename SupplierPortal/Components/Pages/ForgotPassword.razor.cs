using SupplierPortal.Abstractions.Models;
using SupplierPortal.Components.Layout;
using System.Net;

namespace SupplierPortal.Components.Pages
{
    public partial class ForgotPassword
    {
        /// <summary>
        /// Propiedad que contiene un mensaje de error
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;
        public bool Busy { get; set; } = false;

        /// <summary>
        /// Objeto que contiene las credenciales ingresadas por el usuario.
        /// </summary>
        private ForgotPasswordModel forgotPasswordModel { get; set; } = new ForgotPasswordModel();

        public async Task OnSubmit()
        {
            ErrorMessage = string.Empty;
            Busy = true;
            var response = await HttpClient.PostAsJsonAsync("api/Auth/ForgotPassword", forgotPasswordModel);
            if (response.StatusCode is HttpStatusCode.OK)
            {
                string responseBody = await response.Content.ReadAsStringAsync();
                SuccessMessage = $"Hemos enviado un link de recuperación de contraseña al correo: \n {responseBody}";
            }
            else
            {
                ErrorMessage = await response.Content.ReadAsStringAsync();
            }
            Busy = false;
        }
    }
}

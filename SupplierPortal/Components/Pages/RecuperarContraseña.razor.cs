using SupplierPortal.Abstractions.Models;
using System.Net;

namespace SupplierPortal.Components.Pages
{
    public partial class RecuperarContraseña
    {
        [Parameter]
        public int? UserId { get; set; }
        public RestorePasswordModel restorePasswordModel { get; set; } = new RestorePasswordModel();
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;
        public bool Requesting { get; set; } = false;
        public bool Forgotten = false;

        public string Title { get { return Forgotten ? "Recuperar contraseña" : "Establecer Contraseña"; } }

        protected override async Task OnInitializedAsync()
        {
            bool conditionMet = await IsValidRequest();

            if (!conditionMet)
            {
                // Redirigir a otra página si no se cumple la condición
                Navigation.NavigateTo("/Forbidden");
            }
        }

        private async Task<bool> IsValidRequest()
        {
            var uri = new Uri(Navigation.Uri);
            var queryParams = System.Web.HttpUtility.ParseQueryString(uri.Query);

            var Token = queryParams["token"];
            Forgotten = Convert.ToBoolean(queryParams["forgotten"] ?? "false");
            if (Token is not null && Token != string.Empty) restorePasswordModel.Token = Token;

            if (UserId is not null)
            {
                var isValidtoken = await AccountService.ValidateToken(Token, (int)UserId);
                return isValidtoken;
            }
            return false;
        }

        protected async Task OnRestore()
        {
            if (restorePasswordModel.IsValid)
            {
                Requesting = true;
                StateHasChanged();
                var response = await HttpClient.PostAsJsonAsync($"api/Auth/RestorePassword/{UserId}", restorePasswordModel);
                if (response.StatusCode is HttpStatusCode.OK)
                {
                    Requesting = false;
                    StateHasChanged();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    SuccessMessage = $"{responseBody}. Usted será redirigido al login.";
                    StateHasChanged();
                    await Task.Delay(5000);
                    Navigation.NavigateTo("/login");
                }
                else
                {
                    Requesting = false;
                    StateHasChanged();
                    ErrorMessage = await response.Content.ReadAsStringAsync();
                }
            }
        }
    }
}

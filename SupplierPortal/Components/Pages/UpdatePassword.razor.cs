using SupplierPortal.Abstractions.Models;
using System.Net;

namespace SupplierPortal.Components.Pages
{
    public partial class UpdatePassword
    {
        public RestorePasswordModel restorePasswordModel { get; set; } = new RestorePasswordModel();
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        protected async Task OnRestore()
        {
            if (restorePasswordModel.IsValid)
            {
                var user = await AccountService.GetUser();
                try
                {
                    if(user is not null)
                    {
                        var result = await AccountService.SetPassword(user.Id, restorePasswordModel.Password);
                        Navigation.NavigateTo("/");
                    }
                }
                catch (Exception exception)
                {
                    Logger.LogError($"Hubo un error al actualizar la contraseña {exception.Message}");
                }
            }
        }
    }
}

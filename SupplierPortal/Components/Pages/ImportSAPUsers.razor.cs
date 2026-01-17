using Radzen.Blazor;
using SupplierPortal.Abstractions.Enumerations;
using SupplierPortal.Abstractions.Helpers;
using System.Data;

namespace SupplierPortal.Components.Pages
{
    public partial class ImportSAPUsers
    {
        [CascadingParameter] public List<BreadcrumbItem> pageBreadcrumbs { get; set; }
        private string errorMessage = string.Empty;
        private bool isLoading = false;
        private bool isVisible = false;
        private bool isVisibleRolA = false;
        private bool isVisibleRolB = false;
        private int valueRol = 0;
        private string successMessage = string.Empty;
        private string pageTitle = "Importar usuario SAP";
        private UserImportFilterModel filterModel { get; set; } =  new UserImportFilterModel();
        private RadzenDataGrid<SAPBusinessPartner> grdSAPUsers;
        private IQueryable<SAPBusinessPartner> dataSAPUsers;
        private User? user;

        protected override async Task OnInitializedAsync()
        {
            try
            {                             
                await base.OnInitializedAsync();
                await LoadDataProvider();
                await LoadPageBreadcrumbs();               
                await LoadSapUser();
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }
        private async Task LoadPageBreadcrumbs()
        {
            pageBreadcrumbs.Clear();
            pageBreadcrumbs.Add(new BreadcrumbItem { Title = "Gestión de usuarios", Url = "/users", IsActive = false });
            pageBreadcrumbs.Add(new BreadcrumbItem { Title = pageTitle, Url = "/users/import", IsActive = true });
        }
        private async Task LoadDataProvider()
        {
            user = await AccountService.GetUser();
            isVisible = false;                     
            if (user?.RolId == (int)RolType.Administrador || user?.RolId == (int)RolType.Comprador)
            {
                isVisible = true;
            }
        }
        private async Task LoadSapUser()
        {
            try
            {
                errorMessage = "";
                successMessage = "";
                isLoading = true;
                dataSAPUsers = null;
                if (string.IsNullOrEmpty(filterModel.Code))
                    return;
                List<SAPBusinessPartner>? data = null;
                switch(filterModel.Code)
                {
                    case "BUP003":
                        data = await SapServices.GetBusinessPartnerEnabledEmployees();
                        isVisibleRolA = true;
                        isVisibleRolB = false;
                        break;
                    case "FLVN00":
                        data = await SapServices.GetBusinessPartnerEnabledSupliners();
                        data?.ForEach(x => x.RolId = 3);
                        isVisibleRolA = false;
                        isVisibleRolB = true;
                        break;
                }
                if (data != null)
                {
                    data = await AccountService.FilterSAPUsers(data, filterModel.Name, filterModel.User);
                    dataSAPUsers = data.AsQueryable();
                }
            }
            finally
            {
                isLoading = false;
            }
        }
        private async Task ShowLoading()
        {
            isLoading = true;
            await Task.Yield();
            isLoading = false;
        }

        public async Task PerformSearch()
        {
            try
            {
              
                await LoadSapUser();
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        public async Task ClearSearch()
        {
            try
            {              
                await filterModel.Clear();
                await LoadSapUser();
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }
        private void OnOptionChanged(SAPBusinessPartner sapUser, object valorSeleccionado)
        {            
            sapUser.RolId = (int)valorSeleccionado;            
        }
        private async Task ImportUserSAP(SAPBusinessPartner sapUser)
        {
            try
            {
                errorMessage = "";
                successMessage = "";
                if (sapUser.RolId == 0)
                {
                    errorMessage = "Selecciona un rol";
                    return;
                }
                if (!sapUser.Email.IsEmail())
                {
                    errorMessage = "Correo no válido";
                    return;
                }
                if (sapUser.RolId == (int)RolType.Administrador &&  user?.RolId != (int)RolType.Administrador)
                {
                    errorMessage = "Solo los Administradores pueden crear otro administrador";
                    return;
                }
                if (sapUser.RolId == (int)RolType.Proveedor && String.IsNullOrEmpty (sapUser.RFC))
                {
                    errorMessage = "El usuario es de tipo proveedor y el RFC es requerido";
                    return;
                }
                var result = await AccountService.AddSAPUser(new User() 
                { 
                    Correo = sapUser.Email,
                    Usuario = sapUser.Id, 
                    Nombre = sapUser.BusinessName, 
                    RolId = sapUser.RolId, 
                    Rfc = sapUser.RFC 
                });
                if (!result.Result)
                {
                    errorMessage = result.Message; 
                    return;
                }
                successMessage = result.Message;                 
                var data = dataSAPUsers.ToList();
                data.Remove(sapUser);
                dataSAPUsers = data.AsQueryable();
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }
        private void Close()
        {
            Navigation.NavigateTo($"/users");
        }
    }
}

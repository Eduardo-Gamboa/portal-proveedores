using Radzen.Blazor;
using SupplierPortal.Core.Repository;
using SupplierPortal.ProviderData.Interfaces;

namespace SupplierPortal.Components.Pages
{
    public partial class Users
    {
        [Inject]
        IDbConnectContext dbConnectContext { get; set; }

        [Inject]
        ISapService sapService { get; set; }

        [CascadingParameter]
        public List<BreadcrumbItem> PageBreadcrumbs { get; set; }

        RadzenDataGrid<User> UsersGrid;
        int count;
        IEnumerable<User> UsersData;
        bool isLoading = false;
        string PageTitle = "Gestión de usuarios";
        private string ErrorMessage = String.Empty;
        UsersFilterModel filterModel = new UsersFilterModel();

        [Parameter]
        public string ProvaiderID { get; set; }


        protected override async Task OnInitializedAsync()
        {
            LoadPageBreadcrumbs();
            await LoadData();
            await base.OnInitializedAsync();
        }
        private void LoadPageBreadcrumbs()
        {
            PageBreadcrumbs.Clear();
            PageBreadcrumbs.Add(new BreadcrumbItem { Title = PageTitle, Url = "/users", IsActive = true });
        }
        async Task LoadData()
        {
            try
            {
                isLoading = true;
                
                var spGetUsers = new spGetUsers(dbConnectContext);
                
                if (filterModel.User is not null) spGetUsers.Username = filterModel.User;
                if (filterModel.Name is not null) spGetUsers.Name = filterModel.Name;
                if (filterModel.Rfc is not null) spGetUsers.Rfc = filterModel.Rfc;
                if (filterModel.Status is not null) spGetUsers.Status = filterModel.Status;
                if (filterModel.RoleIds is not null) spGetUsers.RoleIds = filterModel.RoleIds.Any() ? string.Join(",", filterModel.RoleIds) : null;
                if (filterModel.StartDate is not null) spGetUsers.StartDate = filterModel.StartDate;
                if (filterModel.EndDate is not null) spGetUsers.EndDate = filterModel.EndDate;
                
                var result = await spGetUsers.GetList<User>();
                
                if (result is not null)
                {
                    UsersData = result;
                }
                
                isLoading = false;
            }
            catch (Exception ex)
            {
                logger.LogError("Error en LoadData(): {ErrorMessage}", ex.Message);
                ErrorMessage = ex.Message;
            }
        }

        public async Task PerformSearch()
        {
            await LoadData();
            await UsersGrid.Reload();
        }

        public async Task ClearSearch()
        {
            filterModel.Clear();
            await LoadData();
            await UsersGrid.Reload();
        }

        public async Task EnableUser(int UserId, string Username)
        {
            try
            {
                var sapUser = (await sapService.GetBusinessPartnerById(Username) ?? new List<SAPBusinessPartner>()).FirstOrDefault();
                
                spEnableUser spEnableUser = new spEnableUser(dbConnectContext) { UserId = UserId };
                
                if (sapUser is not null)
                {
                    spEnableUser.Email = sapUser.Email;
                    spEnableUser.BussinesName = sapUser.BusinessName;
                    spEnableUser.TaxId = sapUser.RFC;
                }
                else
                {
                    spEnableUser.Email = "admin@system.local";
                    spEnableUser.BussinesName = "Administrador del Sistema";
                    spEnableUser.TaxId = "SYSTEM001";
                }
                
                await spEnableUser.GetList<dynamic>();
                await LoadData();
                await UsersGrid.Reload();
                await AccountService.ForgotPassword(Username);
            }
            catch (Exception exception)
            {
                logger.LogError("Error al habilitar usuario {UserId}: {ErrorMessage}", UserId, exception.Message);
                ErrorMessage = exception.Message;
            }
        }

        public async Task DisableUser(int UserId)
        {
            try
            {
                spDisableUser spDisableUser = new spDisableUser(dbConnectContext) { UserId = UserId };
                await spDisableUser.GetList<dynamic>();
                await LoadData();
                await UsersGrid.Reload();
            }
            catch (Exception ex)
            {
                logger.LogError("Error al deshabilitar usuario {UserId}: {ErrorMessage}", UserId, ex.Message);
                ErrorMessage = ex.Message;
            }
        }

        public async Task UnblockUser(int UserId)
        {
            try
            {
                spUnblockUser spUnblockUser = new spUnblockUser(dbConnectContext) { UserId = UserId };
                await spUnblockUser.GetList<dynamic>();
                await LoadData();
                await UsersGrid.Reload();
            }
            catch (Exception ex)
            {
                logger.LogError("Error al desbloquear usuario {UserId}: {ErrorMessage}", UserId, ex.Message);
                ErrorMessage = ex.Message;
            }
        }
    }
}

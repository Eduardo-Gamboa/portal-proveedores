using SupplierPortal.Abstractions.Models;
using SupplierPortal.Core.Repository;
using SupplierPortal.ProviderData.Interfaces;

namespace SupplierPortal.Components.Pages.Components
{
    public partial class UsersFilterForm
    {
        [Inject]
        IDbConnectContext dbConnectContext { get; set; }

        [Parameter]
        public UsersFilterModel usersFilterModel { get; set; }

        [Parameter]
        public EventCallback OnSearch { get; set; }

        [Parameter]
        public EventCallback OnClear { get; set; }

        public List<Role> roles = new List<Role>();

        protected override async Task OnInitializedAsync()
        {
            var spGetRoles = new spGetRoles(dbConnectContext);
            roles = await spGetRoles.GetList<Role>() ?? new List<Role>();
        }

        public DateTime? GetMinEndDate()
        {
            return usersFilterModel.StartDate;
        }

        public DateTime? GetMaxStartDate()
        {
            return usersFilterModel.EndDate;
        }
    }
}

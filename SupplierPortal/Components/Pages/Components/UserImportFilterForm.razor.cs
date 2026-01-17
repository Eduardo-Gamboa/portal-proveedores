namespace SupplierPortal.Components.Pages.Components
{
    public partial class UserImportFilterForm
    {
        [Inject] IDataSettingsServices DataServices { get; set; }
        [Parameter] public UserImportFilterModel userImportFilterModel { get; set; } = new UserImportFilterModel();
        [Parameter] public EventCallback OnSearch { get; set; }

        [Parameter] public EventCallback OnClear { get; set; }

        private List<ItemCombo> SapCodes = new List<ItemCombo>();

        protected override async Task OnInitializedAsync()
        {

            SapCodes = await DataServices.GetCombo("CodigosSAP");
            userImportFilterModel.Code = "FLVN00";
        }
    }
}

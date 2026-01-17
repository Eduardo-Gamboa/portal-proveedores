namespace SupplierPortal.Components.Pages.Components
{
    partial class InvoicesFilterForm
    {
        [Inject] IDataSettingsServices DataServices { get; set; }
        [Parameter] public InvoicesFilterModel invoicesFilterModel { get; set; }
        [Parameter] public EventCallback OnSearch { get; set; }
        [Parameter] public EventCallback OnClear { get; set; }

        private DateTime minFecha;
        private DateTime maxFecha;
        private List<ItemCombo> InvoiceStatus = new List<ItemCombo>();
        private List<ItemCombo> InvoiceType = new List<ItemCombo>();

        protected override async Task OnInitializedAsync()
        {
            InvoiceStatus = await DataServices?.GetCombo("EstatusFactura");
            InvoiceType = await DataServices?.GetCombo("TipoComprobante");
            minFecha = DateTime.Now.AddMonths(-6);
            maxFecha = DateTime.Now;
        }

        public DateTime? GetMinEndDate()
        {
            return invoicesFilterModel.StartDate;
        }

        public DateTime? GetMaxStartDate()
        {
            return invoicesFilterModel.EndDate;
        }

        private async Task OnClearClick()
        {
            // Invoca el EventCallback en el padre
            if (OnClear.HasDelegate)
            {
                await OnClear.InvokeAsync(null);
            }
        }
    }
}

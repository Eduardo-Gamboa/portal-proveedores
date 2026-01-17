using SupplierPortal.Abstractions.Models;

namespace SupplierPortal.Components.Pages.Components
{
    public partial class OrdersFilterForms
    {
        [Inject]
        IDataSettingsServices DataServices { get; set; }
        [Parameter]
        public OrderFilterModel orderFilterModel { get; set; } 

        [Parameter]
        public EventCallback OnSearch { get; set; }

        [Parameter]
        public EventCallback OnClear { get; set; }
        private DateTime minFecha;
        private DateTime maxFecha;
        private List<ItemCombo> Branchs = new List<ItemCombo>();
        private List<ItemCombo> Plazas = new List<ItemCombo>();
        private List<ItemCombo> OrderTypes = new List<ItemCombo>();
        private List<ItemCombo> Status = new List<ItemCombo>();
        private DateTime date = DateTime.Now;

        public bool BlockSubmit { 
            get
            {
                return orderFilterModel.StartDate is null || orderFilterModel.EndDate is null;
            }
        }
        protected override async Task OnInitializedAsync()
        {
            Plazas = await DataServices.GetCombo("Plazas");
            OrderTypes = await DataServices.GetCombo("TipoOrden");
            Status = await DataServices.GetCombo("Estado");
            orderFilterModel = new OrderFilterModel();
            minFecha = DateTime.Now.AddMonths(-6);
            maxFecha = DateTime.Now;
            var plazas = string.Join(',', Plazas.Select(x => x.Value).ToArray());
            Branchs = await DataServices.GetCombo("Sucursales", plazas);
        }
        private async Task OnChangePlazas(object value)
        {
            if (orderFilterModel.Plaza == null || orderFilterModel.Plaza.Count == 0)
            {
                var plazas = string.Join(',', Plazas.Select(x => x.Value).ToArray());
                Branchs = await DataServices.GetCombo("Sucursales", plazas);
            }
            else
            {
                Branchs = await DataServices.GetCombo("Sucursales", string.Join(',', Plazas.Where(y => orderFilterModel.Plaza.Contains(y.Value)).Select(x => x.Value).ToArray()));            
            }
        }
        private async Task OnClearClick()
        {                    
            // Invoca el EventCallback en el padre
            if (OnClear.HasDelegate)
            {
                await OnClear.InvokeAsync(null);
                var plazas = string.Join(',', Plazas.Select(x => x.Value).ToArray());
                Branchs = await DataServices.GetCombo("Sucursales", plazas);
            }         
        }
        public DateTime? GetMinEndDate()
        {
            return orderFilterModel.StartDate;
        }

        public DateTime? GetMaxStartDate()
        {
            return orderFilterModel.EndDate;
        }
    }
}

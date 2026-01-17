using Radzen.Blazor;
using SupplierPortal.Abstractions.Enumerations;
using System.Text.Json;

namespace SupplierPortal.Components.Pages
{
    partial class Invoices
    {
        [CascadingParameter] public List<BreadcrumbItem> PageBreadcrumbs { get; set; }
        [CascadingParameter(Name = "SelectedProvider")] public SelectedProvider SelectedProvider { get; set; }
        public string PageTitle { get; set; } = "Listado de Facturas";
        InvoicesFilterModel filterModel { get; set; } = new InvoicesFilterModel();
        private string errorMessage = string.Empty;
        private User? user;
        private bool isInvoiceVisible = true;
        private bool isSupplinerNameVisible = true;
        private string proveedorId = string.Empty;
        private string providerName = string.Empty;
        private IEnumerable<SAPInvoice> dataInvoices;
        private RadzenDataGrid<SAPInvoice> grdInvoices;
        private bool isLoading = false;

        /// <summary>
        /// Invoca los metodos para cargar la informacion necesaria despues de inicializar el componente.
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            try
            {
                SelectedProvider.OnChange += StateHasChanged;
                LoadPageBreadcrumbs();
                await LoadDataProvider();               
                await LoadDataAsync();
                await base.OnInitializedAsync();
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        /// <summary>
        /// Invoca los metodos para cargar los datos del proveedor una vez que se renderizo el componente.
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                StateHasChanged();
            }
            if (SelectedProvider.Usuario != null && SelectedProvider.Usuario != proveedorId)
            {
                await LoadDataProvider();
                await LoadDataAsync();
                StateHasChanged();
            }

        }

        /// <summary>
        /// Carga la informacion del breadcrumb
        /// </summary>
        private void LoadPageBreadcrumbs()
        {
            PageBreadcrumbs.Clear();
            PageBreadcrumbs.Add(new BreadcrumbItem { Title = PageTitle, Url = "/invoices", IsActive = true });
        }

        /// <summary>
        /// Carga los datos del proveedor seleccionado o en su defecto del proveedor ligado al usuario actual.
        /// </summary>
        /// <returns></returns>
        private async Task LoadDataProvider()
        {
            user = await AccountService.GetUser();
            isInvoiceVisible = false;
            if (user?.RolId == (int)RolType.Proveedor)
            {
                proveedorId = user?.Usuario;
                providerName = $"{user?.Usuario}-{user?.Nombre}";
                isInvoiceVisible = true;
            }
            isSupplinerNameVisible = false;
            if (user?.RolId == (int)RolType.Administrador || user?.RolId == (int)RolType.Comprador)
            {
                proveedorId = SelectedProvider.Usuario;
                providerName = $"{SelectedProvider.Usuario}-{SelectedProvider.Nombre}";
                isSupplinerNameVisible = true;
            }
        }

        /// <summary>
        /// Carga los datos de la lista de facturas
        /// </summary>
        /// <returns></returns>
        private async Task LoadDataAsync()
        {
            try
            {
                errorMessage = "";
                dataInvoices = null;
                isLoading = true;
                if (user?.RolId == (int)RolType.Administrador || user?.RolId == (int)RolType.Comprador)
                {
                    proveedorId = SelectedProvider.Usuario;
                    providerName = $"{SelectedProvider.Usuario}-{SelectedProvider.Nombre}";
                    if (String.IsNullOrEmpty(proveedorId))
                    {
                        errorMessage = "Es necesario elegir un proveedor antes de ver el listado de facturas.";
                        return;
                    }
                }
                filterModel.Supplier = proveedorId;
                var response = await SapServices.GetInvoices(filterModel);
                dataInvoices = response.AsQueryable();
            }
            finally
            {
                isLoading = false;
            }
        }

        /// <summary>
        /// Refresca la lista de facturas ya filtrada
        /// </summary>
        /// <returns></returns>
        public async Task PerformSearch()
        {
            await LoadDataAsync();
            await grdInvoices.Reload();
        }

        /// <summary>
        /// Limpia los filtros y actualiza la lista de facturas
        /// </summary>
        /// <returns></returns>
        public async Task ClearSearch()
        {
            filterModel.Clear();
            await LoadDataAsync();
            await grdInvoices.Reload();
        }

        /// <summary>
        /// Muestra el spinner que indica que la app esta cargando
        /// </summary>
        /// <returns></returns>
        private async Task ShowLoading()
        {
            isLoading = true;
            await Task.Yield();
            isLoading = false;
        }

        /// <summary>
        /// Navega a la pantalla de detalles de factura
        /// </summary>
        /// <param name="invoice"></param>
        /// <returns></returns>
        private async Task OpenInvoice(SAPInvoice invoice)
        {
            try
            {
                var serializedInvoice = JsonSerializer.Serialize(invoice);
                await JS.InvokeVoidAsync("sessionStorage.setItem", $"{invoice.UUID}", serializedInvoice);
                Navigation.NavigateTo($"invoice-details/{invoice.UUID}");
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }    
    }
}

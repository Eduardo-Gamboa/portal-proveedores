using Radzen.Blazor;
using SupplierPortal.Abstractions.Enumerations;

namespace SupplierPortal.Components.Pages
{
     /// <summary>
     /// Componente para el listado de ordenes de compra
     /// </summary>
     /// <seealso cref="Microsoft.AspNetCore.Components.LayoutComponentBase" />
     public partial class Orders
     {
          [CascadingParameter] public List<BreadcrumbItem> pageBreadcrumbs { get; set; }
          [CascadingParameter(Name = "SelectedProvider")] public SelectedProvider SelectedProvider { get; set; }
          private string errorMessage = string.Empty;
          private string providerName = string.Empty;
          private bool isLoading = false;
          private string pageTitle = "Listado de órdenes de compra";
          private bool isInvoiceVisible = true;
          private bool isSupplinerNameVisible = true;
          private string razonSocialSeleccionada = string.Empty;
          private string tipoOrdenSeleccionado = string.Empty;
          private RadzenDataGrid<SAPOrder> grdOrders;
          private User? user;
          private IQueryable<SAPOrder> dataOrders;
          private IList<SAPOrder> selectedOrders = new List<SAPOrder>();
          private OrderFilterModel filterModel = new OrderFilterModel();
          private string proveedorId = String.Empty;
          /// <summary>
          /// Method invoked after each time the component has been rendered interactively and the UI has finished
          /// updating (for example, after elements have been added to the browser DOM). Any <see cref="T:Microsoft.AspNetCore.Components.ElementReference" />
          /// fields will be populated by the time this runs.
          /// This method is not invoked during prerendering or server-side rendering, because those processes
          /// are not attached to any live browser DOM and are already complete before the DOM is updated.
          /// Note that the component does not automatically re-render after the completion of any returned <see cref="T:System.Threading.Tasks.Task" />,
          /// because that would cause an infinite render loop.
          /// </summary>
          /// <param name="firstRender">Set to <c>true</c> if this is the first time <see cref="M:Microsoft.AspNetCore.Components.ComponentBase.OnAfterRender(System.Boolean)" /> has been invoked
          /// on this component instance; otherwise <c>false</c>.</param>
          /// <remarks>
          /// The <see cref="M:Microsoft.AspNetCore.Components.ComponentBase.OnAfterRender(System.Boolean)" /> and <see cref="M:Microsoft.AspNetCore.Components.ComponentBase.OnAfterRenderAsync(System.Boolean)" /> lifecycle methods
          /// are useful for performing interop, or interacting with values received from <c>@ref</c>.
          /// Use the <paramref name="firstRender" /> parameter to ensure that initialization work is only performed
          /// once.
          /// </remarks>
          protected override async Task OnAfterRenderAsync(bool firstRender)
          {
               if (firstRender)
               {
                    StateHasChanged();
               }
               if (SelectedProvider.Usuario != null && SelectedProvider.Usuario != proveedorId)
               {
                    await LoadDataProvider();
                    await LoadSapOrders();
                    StateHasChanged();
               }

          }
          /// <summary>
          /// Method invoked when the component is ready to start, having received its
          /// initial parameters from its parent in the render tree.
          /// Override this method if you will perform an asynchronous operation and
          /// want the component to refresh when that operation is completed.
          /// </summary>
          protected override async Task OnInitializedAsync()
          {
               try
               {
                    SelectedProvider.OnChange += StateHasChanged;
                    await LoadPageBreadcrumbs();
                    await base.OnInitializedAsync();
                    await LoadDataProvider();
                    await LoadSapOrders();
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
          }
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
          private async Task LoadPageBreadcrumbs()
          {
               pageBreadcrumbs.Clear();
               pageBreadcrumbs.Add(new BreadcrumbItem { Title = pageTitle, Url = "/Orders", IsActive = true });
          }
          private async Task ShowLoading()
          {
               isLoading = true;
               await Task.Yield();
               isLoading = false;
          }
          private async Task LoadSapOrders()
          {
               try
               {
                    errorMessage = "";
                    dataOrders = null;
                    isLoading = true;

                    if (user?.RolId == (int)RolType.Administrador || user?.RolId == (int)RolType.Comprador)
                    {
                         proveedorId = SelectedProvider.Usuario;
                         providerName = $"{SelectedProvider.Usuario}-{SelectedProvider.Nombre}";
                         if (String.IsNullOrEmpty(proveedorId))
                         {
                              ShowAlert("Es necesario elegir un proveedor antes de ver el listado de órdenes de compra.");
                              return;
                         }
                    }
                    filterModel.Supplier = proveedorId;
                    var response = await SapServices.GetOrders(filterModel);
                    dataOrders = response.AsQueryable();
               }
               finally
               {
                    isLoading = false;
               }
          }
          private async Task OpenOrder(SAPOrder orderId)
          {
               try
               {
                    Navigation.NavigateTo($"/orderDetails/{orderId.NoOrden}/{orderId.Sucursal}");
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
          }
          private async Task OnSelectOrder(SAPOrder orden, bool isSelected)
          {
               errorMessage = "";
               if (isSelected)
               {
                    if (selectedOrders.Count == 0)
                    {
                         // Primera orden seleccionada establece razón social y tipo de orden
                         razonSocialSeleccionada = orden.RazonSocial;
                         tipoOrdenSeleccionado = orden.TipoOrden;
                         selectedOrders.Add(orden);
                    }
                    else
                    {
                         // Verificar si la orden cumple con las restricciones
                         if (orden.RazonSocial != razonSocialSeleccionada)
                         {
                              ShowAlert("No es posible elegir órdenes de compra con diferente razón social");
                              orden.Seleccionada = false;
                              return;
                         }

                         if (orden.TipoOrden != tipoOrdenSeleccionado)
                         {
                              ShowAlert("No es posible elegir órdenes de compra de diferente tipo");
                              orden.Seleccionada = false;
                              return;
                         }

                         selectedOrders.Add(orden);
                    }
               }
               else
               {
                    // Deseleccionar la orden de compra
                    selectedOrders.Remove(orden);
                    if (selectedOrders.Count == 0)
                    {
                         // Si no quedan órdenes seleccionadas, restablecer los filtros
                         razonSocialSeleccionada = null;
                         tipoOrdenSeleccionado = null;
                    }
               }
          }
          private async Task OpenInvoice()
          {
               try
               {
                    if (selectedOrders.Count == 0)
                    {
                         ShowAlert("Tiene que elegir una o varias ordenes compra");
                         return;
                    }

                    var result = await DialogService.OpenAsync<OrderInvoice>($"Cargar archivos de factura"
                        , new Dictionary<string, object>() { { "Orders", selectedOrders.ToList() } }
                       , new DialogOptions() { WrapperCssClass = "fixed top-0 left-0 z-[999999]" });
                    if (result == null)
                         return;
                    InvoiceResponse response = (InvoiceResponse)result;
                    await AppStateService.SaveStateAsync("orders", response);
                    Navigation.NavigateTo($"/ordersDetailsInvoices");
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
          }
          private async Task Export(string type)
          {
               try
               {
                    var names = grdOrders.ColumnsCollection.Where(x => !string.IsNullOrEmpty(x.Property)).Select(c => new TableColumn() { Name = c.Property, Title = c.Title, Format = c.FormatString }).ToList();
                    if (type == "excel")
                    {

                         var excelBytes = await FileServices.ExportExcel(new DataRequest<SAPOrder>() { FileName = "order", Data = dataOrders.ToList() }, names);
                         await JS.InvokeVoidAsync("downloadExcelFile", Convert.ToBase64String(excelBytes), $"order{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx");
                         return;
                    }
                    var pdfBytes = await FileServices.ExportPdf(new DataRequest<SAPOrder>() { FileName = "order", Data = dataOrders.ToList() }, names);
                    await JS.InvokeVoidAsync("downloadPdfFile", Convert.ToBase64String(pdfBytes), $"order{DateTime.Now.ToString("yyyyMMddHHmmss")}.pdf");
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
          }
          private async Task PerformSearch()
          {
               try
               {
                    await LoadSapOrders();
                    selectedOrders = new List<SAPOrder>();
                    razonSocialSeleccionada = null;
                    tipoOrdenSeleccionado = null;
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
          }
          private async Task ClearSearch()
          {
               try
               {
                    await filterModel.Clear();
                    selectedOrders = new List<SAPOrder>();
                    razonSocialSeleccionada = null;
                    tipoOrdenSeleccionado = null;
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
          }
          private void ShowAlert(string mensaje)
          {
               errorMessage = mensaje;
          }
     }
}

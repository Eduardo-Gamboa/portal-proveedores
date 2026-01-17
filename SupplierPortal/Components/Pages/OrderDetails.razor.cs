using Radzen.Blazor;
using SupplierPortal.Abstractions.Enumerations;
using SupplierPortal.Abstractions.Models;

namespace SupplierPortal.Components.Pages
{
     /// <summary>
     /// Componerne para el detalle de las ordenes de compra
     /// </summary>
     /// <seealso cref="Microsoft.AspNetCore.Components.ComponentBase" />
     public partial class OrderDetails
     {
          [CascadingParameter] public List<BreadcrumbItem> pageBreadcrumbs { get; set; }
          [CascadingParameter(Name = "SelectedProvider")] public SelectedProvider SelectedProvider { get; set; }
          [Parameter] public string NoOrder { get; set; }
          [Parameter] public string Branch { get; set; }
          int count;
          private string pageTitle = "Detalle órdenes de compra";
          private bool isSupplinerNameVisible = true;
          private bool isRejectVisible = false;
          private string providerName = string.Empty;
          private string proveedorId = String.Empty;
          private string errorMessage = string.Empty;
          private bool isVisibleRecepcion = false;
          private string rfc = string.Empty;
          private string razonSocial = string.Empty;
          bool isLoading = false;
          SAPOrder orderData = new SAPOrder();
          List<SAPOrderDetail> SelectedData = new List<SAPOrderDetail>();
          RadzenDataGrid<SAPOrderDetail> grdDetailsOrder;
          IQueryable<SAPOrderDetail> detailsOrder;
          private User? user;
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
               if (SelectedProvider.Usuario != proveedorId)
               {
                    user = await AccountService.GetUser();
                    if (user?.RolId == (int)RolType.Administrador || user?.RolId == (int)RolType.Comprador)
                    {
                         proveedorId = SelectedProvider.Usuario;
                         providerName = $"{SelectedProvider.Usuario}-{SelectedProvider.Nombre}";
                         isSupplinerNameVisible = true;
                    }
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
                    await LoadPageBreadcrumbs();
                    await base.OnInitializedAsync();
                    await LoadPrivilege();
                    await LoadSapOrders();
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
          }
          private async Task<bool> GetAllValue()
          {
               if (SelectedData?.Any() != true)
                    return false;
               if (!detailsOrder.All(data => SelectedData.Contains(data)))
                    return false;
               return detailsOrder.Any(data => SelectedData.Contains(data));

          }
          private async Task CheckBoxChangeAll(bool? isChecked)
          {
               if (isChecked == null || isChecked == false)
                    SelectedData = new List<SAPOrderDetail>();
               else
                    SelectedData = detailsOrder.Where(data => data.Estado != "Rechazado").ToList();
          }
          private async Task CheckBoxChange(bool isChecked, SAPOrderDetail data)
          {
               if (SelectedData == null)
                    SelectedData = new List<SAPOrderDetail>();
               if (isChecked)
                    SelectedData.Add(data);
               else
                    SelectedData.Remove(data);
          }
          private async Task LoadPrivilege()
          {
               user = await AccountService.GetUser();
               if (user?.RolId == (int)RolType.Proveedor)
               {
                    proveedorId = user?.Usuario;
                    providerName = $"{user?.Usuario}-{user?.Nombre}";
                    rfc = user?.Rfc;
                    razonSocial = user?.Nombre;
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
               pageBreadcrumbs.Add(new BreadcrumbItem { Title = "Listado de ordenes de compra", Url = "/Orders", IsActive = false });
               pageBreadcrumbs.Add(new BreadcrumbItem { Title = pageTitle, Url = "/orderDetails", IsActive = true });
          }
          private async Task LoadData(LoadDataArgs args)
          {
               try
               {
                    await LoadSapOrders();
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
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
                    isVisibleRecepcion = false;

                    isLoading = true;
                    orderData = await SapServices.GetOrder(NoOrder, Branch);
                    isRejectVisible = false;
                    orderData ??= new SAPOrder();
                    if (orderData?.Estado != "Abierto")
                         isVisibleRecepcion = true;
                    orderData.OrderDetails = await SapServices.GetOrderDetailsReject(NoOrder, Branch, orderData?.Estado, orderData?.TipoOrden);
                    if (orderData.OrderDetails != null)
                    {
                         detailsOrder = orderData.OrderDetails?.AsQueryable();
                         count = orderData.OrderDetails.Count();
                         if (orderData.OrderDetails.Where(x => x.Estado == "Activo").Any() && orderData?.Estado == "Abierto" && user?.RolId == (int)RolType.Proveedor)
                              isRejectVisible = true;
                    }
                    else if (orderData?.Estado == "Abierto" && user?.RolId == (int)RolType.Proveedor)
                         isRejectVisible = true;

               }
               finally
               {
                    isLoading = false;
               }
          }
          private async Task RejectData(SAPOrderDetail data)
          {
               try
               {
                    await OpenReject(new List<SAPOrderDetail>() { data });
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
               finally
               {
                    await grdDetailsOrder.Reload();
               }
          }
          private async Task AllRejectData()
          {
               try
               {
                    List<SAPOrderDetail> data = detailsOrder.ToList();
                    if (SelectedData != null && SelectedData.Any())
                         await OpenReject(SelectedData);

                    else
                         await OpenReject(detailsOrder.ToList());
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
               finally
               {
                    await grdDetailsOrder.Reload();
               }
          }
          private async Task OpenReject(List<SAPOrderDetail> data)
          {
               var result = await DialogService.OpenAsync<OrderDetailsReject>($"Motivo de rechazo"
                  , new Dictionary<string, object>() { { "order", orderData }, { "details", data } }
                  , new DialogOptions() { Style = "width:auto; height:auto;", Resizable = true, Draggable = true });
               SelectedData = new List<SAPOrderDetail>();
          }
          public async Task Export(string type)
          {
               try
               {
                    var headerInfo = new {
                         // Datos de la orden (desde orderData - cargado línea 164)
                         NoOrden = orderData?.NoOrden ?? "N/A",
                         Estado = orderData?.Estado ?? "N/A",
                         Moneda = orderData?.Moneda ?? "N/A",
                         Total = orderData?.Importe ?? 0,
                         FechaCreacion = orderData?.FechaCreacion ?? DateTime.MinValue,
                         FechaEntrega = orderData?.FechaEntrega,
                         TipoOrden = orderData?.TipoOrden ?? "N/A",
                         TipoOrdenDesc = orderData?.TipoOrdenDescripcion ?? "N/A",
                         
                         // Centro/Planta (desde orderData - cargado línea 164)
                         CentroCodigo = orderData?.Sucursal ?? "N/A",                    // "1000"
                         CentroNombre = orderData?.SucursalDescripcion ?? "N/A",         // "PLANTA MONTERREY"
                         PlazaCodigo = orderData?.Plaza ?? "N/A",                        // "MX01"
                         PlazaNombre = orderData?.PlazaDescripcion ?? "N/A",             // "PLAZA NORTE"
                         
                         // Proveedor (desde orderData - campos RFC, RazonSocial, ProveedorRFC, ProveedorRazonSocial)
                         ProveedorId = orderData?.ProveedorId ?? proveedorId ?? "N/A",                     // Del orderData primero
                         ProveedorNombre = orderData?.ProveedorRazonSocial ?? orderData?.RazonSocial ?? razonSocial ?? "N/A", // Del orderData primero
                         ProveedorRFC = orderData?.ProveedorRFC ?? orderData?.RFC ?? rfc ?? "N/A",         // Del orderData primero
                         ProveedorCompleto = providerName ?? "N/A",                                        // "100123-EMPRESA SA DE CV"
                         
                         // Parámetros URL
                         NumeroOrden = NoOrder ?? "N/A",                                // Desde parámetro URL
                         SucursalURL = Branch ?? "N/A",                                 // Desde parámetro URL
                         
                         // Metadatos
                         FechaGeneracion = DateTime.Now,
                         UsuarioGeneracion = user?.Usuario ?? "Sistema"
                    };
                    
                    
                    
                    var names = grdDetailsOrder.ColumnsCollection.Where(x => !string.IsNullOrEmpty(x.Property)).Select(c => new TableColumn() { Name = c.Property, Title = c.Title, Format = c.FormatString }).ToList();
                    
                    if (type == "excel")
                    {
                         var excelBytes = await FileServices.ExportExcel(new DataRequest<SAPOrderDetail>() { FileName = "orderdetails", Data = detailsOrder.ToList() }, names, headerInfo);
                         await JS.InvokeVoidAsync("downloadExcelFile", Convert.ToBase64String(excelBytes), $"orderdetails{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx");
                         return;
                    }
                    
                    var pdfBytes = await FileServices.ExportPdf(new DataRequest<SAPOrderDetail>() { FileName = "orderdetails", Data = detailsOrder.ToList() }, names, headerInfo);
                    await JS.InvokeVoidAsync("downloadPdfFile", Convert.ToBase64String(pdfBytes), $"orderdetails{DateTime.Now.ToString("yyyyMMddHHmmss")}.pdf");
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
          }

          private void Close()
          {
               Navigation.NavigateTo($"/orders");
          }
     }
}

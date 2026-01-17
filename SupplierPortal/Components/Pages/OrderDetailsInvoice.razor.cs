using Radzen.Blazor;
using SupplierPortal.Abstractions.Helpers;
using SupplierPortal.Abstractions.Models.CFDI;
namespace SupplierPortal.Components.Pages
{
     public partial class OrderDetailsInvoice
     {
          [CascadingParameter] public List<BreadcrumbItem> pageBreadcrumbs { get; set; }
          private System.Globalization.CultureInfo cultureInfo = new System.Globalization.CultureInfo("es-MX");
          private string formatNumeric = "{0:C}";
          private string pageTitle = "Comparación de artículos";
          private string successMessage = String.Empty;
          private string errorMessage = String.Empty;
          private List<Producto> products = new List<Producto>();
          private List<ItemProduct> productTypes = new List<ItemProduct>();
          private List<SAPReceiptDetail> detailsOrders = new List<SAPReceiptDetail>();
          private List<XMLOrderDetail> detailsXml = new List<XMLOrderDetail>();
          RadzenDataGrid<Producto> productData;
          private Comprobante comprobante = new Comprobante();
          private double toleranceValue = 1;
          private double tolerancePercentage = 10;
          private double subTotalRecepcion = 0;
          private double subTotalXML = 0;
          private double totalRecepcion = 0;
          private double totalXML = 0;
          private double impuestoRecepcion = 0;
          private double impuestoXML = 0;
          private bool disabledSave = true;
          private bool disabledSelect = false;
          private bool isSave = false;
          private User? user;
          private InvoiceResponse dataInvoice = new InvoiceResponse();
          // Precio máximo permitido para bonificaciones (OCs con precio $0.00)
          // Permite que proveedores facturen bonificaciones con precio simbólico (ej. $0.01) por requerimientos del SAT
          private const double MAX_PRECIO_BONIFICACION = 0.10;
          // Método para obtener opciones disponibles para el dropdown XMLSKU
          protected override async Task OnInitializedAsync()
          {
               try
               {

                    await LoadPageBreadcrumbs();
                    await LoadData();
                    await UpdateImports();
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
               StateHasChanged();
               await base.OnInitializedAsync();
          }
          private async Task UpdateImports()
          {
               await Task.Run(() =>
               {
                    if (!products.Any())
                         return;
                    impuestoRecepcion = 0;
                    subTotalRecepcion = products.Sum(x => x.RecepcionCantidad * x.RecepcionPrecio);
                    totalRecepcion = products.Sum(x => x.RecepcionCantidad * x.RecepcionPrecio) - impuestoRecepcion;
                    double subtotal = products
                     .Where(y => !string.IsNullOrEmpty(y.XMLSKU))
                     .Sum(x => (x.XMLCantidad * x.XMLPrecio) - x.XMLDescuento);
                    double iva = products
                     .Where(y => !string.IsNullOrEmpty(y.XMLSKU))
                     .Select(x => x.XMLIVA)
                     .FirstOrDefault();
                    impuestoXML = subtotal * iva;
                    subTotalXML = products.Where(y => y.XMLSKU != "").Sum(x => x.XMLCantidad * x.XMLPrecio);
                    double descuentos = products.Where(y => y.XMLSKU != "").Sum(x => x.XMLDescuento);
                    totalXML = products.Where(y => y.XMLSKU != "").Sum(x => x.XMLCantidad * x.XMLPrecio) + impuestoXML - descuentos;
               });
          }
          private async Task LoadPageBreadcrumbs()
          {
               pageBreadcrumbs.Clear();
               pageBreadcrumbs.Add(new BreadcrumbItem { Title = "Listado de ordenes de compra", Url = "/Orders", IsActive = false });
               pageBreadcrumbs.Add(new BreadcrumbItem { Title = pageTitle, Url = "/orderDetails", IsActive = true });
          }

          private async Task LoadData()
          {
               await LoadParameters();
               await LoadOrdersDetails();
               await LoadComprobante();
               await AutomaticUpdateItems();
          }
          private async Task LoadOrdersDetails()
          {
               dataInvoice = await GetDataInvoice();

               // Fix: Agrupar por SKU + PrecioUnitario para diferenciar productos con precio vs bonificaciones
               // Problema: Mismo SKU con diferentes precios (ej. producto $50.83 y bonificación $0.00)
               //           se agrupaban incorrectamente tomando solo el primer precio
               // Solución: Agrupar por ambos campos asegura que bonificaciones y productos con precio
               //           se muestren como filas separadas para correcta relación con XML de factura
               detailsOrders = dataInvoice.ReceiptDetails
                   .GroupBy(c => new { c.SKU, c.PrecioUnitario })
                   .Select(grupo => new SAPReceiptDetail()
                   {
                        SKU = grupo.Key.SKU,
                        Descripcion = grupo.Select(c => c.Descripcion).FirstOrDefault(),
                        Cantidad = Convert.ToDouble(grupo.Sum(c => c.Cantidad)),
                        PrecioUnitario = grupo.Key.PrecioUnitario
                   }).ToList(); ;
          }
          private async Task LoadComprobante()
          {
               dataInvoice = await GetDataInvoice();
               comprobante = dataInvoice.Comprobante;

          }
          private void LoadXmlData()
          {
               detailsXml = comprobante.Conceptos
                   .Where(y => !String.IsNullOrEmpty(y.NoIdentificacion))
                   .GroupBy(c => c.NoIdentificacion)
                   .Select(grupo => new XMLOrderDetail()
                   {
                        Id = grupo.Key,
                        Descripcion = grupo.Select(c => c.Descripcion).FirstOrDefault(),
                        Cantidad = Convert.ToDouble(grupo.Sum(c => c.Cantidad)),
                        CantidadDisponible = Convert.ToDouble(grupo.Sum(c => c.Cantidad)),
                        // Fix: Calcular precio unitario neto considerando descuentos del XML
                        // Problema: ValorUnitario (bruto) causaba errores de tolerancia al comparar vs OC
                        // Solución: Usar Importe (total real) menos descuentos, dividido por cantidad
                        // Esto asegura que el precio refleje el valor neto real después de descuentos
                        PrecioUnitario = Convert.ToDouble(grupo.Select(c => 
                        {
                            // Si el XML especifica descuento, calcularlo
                            if (c.DescuentoSpecified && c.Descuento > 0)
                            {
                                return (c.Importe - c.Descuento) / c.Cantidad;
                            }
                            else
                            {
                                // Si no hay descuento, usar directamente Importe/Cantidad
                                return c.Importe / c.Cantidad;
                            }
                        }).FirstOrDefault())
                   }).ToList();
               productTypes = detailsXml.Select(x => new ItemProduct()
               {
                    Descripcion = $"{x.Descripcion}",
                    NoIdentificacion = x.Id,
                    Cantidad = x.Cantidad,
                    Importe = x.PrecioUnitario
               }).ToList();

          }
          private async Task<InvoiceResponse> GetDataInvoice()
          {
               return dataInvoice = await AppStateService.GetStateAsync<InvoiceResponse>("orders") ?? new InvoiceResponse();
          }
          private async Task LoadParameters()
          {
               var dataTolerance = await DataServices.GetParameter("ToleranciaValor");
               if (dataTolerance != null && !string.IsNullOrEmpty(dataTolerance.Value) && dataTolerance.Value.IsNumeric())
                    toleranceValue = Convert.ToDouble(dataTolerance.Value);
               var dataToleranceP = await DataServices.GetParameter("ToleranciaPorcentaje");
               if (dataToleranceP != null && !string.IsNullOrEmpty(dataToleranceP.Value) && dataToleranceP.Value.IsNumeric())
                    tolerancePercentage = Convert.ToDouble(dataToleranceP.Value);

          }
          private List<ItemProduct> GetAvailableXMLSKUOptions(Producto producto)
          {
               // Calcular la cantidad total ocupada de cada producto en Id1
               var cantidadUsada = new Dictionary<string, double>();
               var idsSeleccionados = products
                   .Where(p => !string.IsNullOrEmpty(p.XMLSKU) && p != producto) // Excluye el producto actual de la verificación
                   .Select(p => p.XMLSKU)
                   .ToHashSet();
               //Calcular los que todavia tienen elementos pendientes
               var idsRestantes = detailsXml
                 .Where(p => p.CantidadDisponible > 0) // Excluye el producto actual de la verificación
                 .Select(p => p.Id)
                 .ToHashSet();
               // Filtrar excluyendo los Ids que ya han sido seleccionados en otros productos
               return productTypes
                    .Where(p => !idsSeleccionados.Contains(p.NoIdentificacion) || p.NoIdentificacion == producto.XMLSKU || idsRestantes.Contains(p.NoIdentificacion)) // Incluye Id2 seleccionado actual para que se muestre
                    .Select(p => p)
                    .OrderBy(o => o.Descripcion)
                    .ToList();

          }
          private async Task OnXMLSKUAutomaticChanged(object value, Producto producto)
          {
               try
               {
                    errorMessage = "";
                    XMLOrderDetail? selectedProducto;
                    selectedProducto = detailsXml.FirstOrDefault(p => p.Id == Convert.ToString(value));
                    if (selectedProducto == null)
                    {
                         producto.XMLSKU = null;
                         producto.PrevioXMLSKU = null;
                         producto.XMLCantidad = 0;
                         producto.XMLPrecio = 0;
                         producto.XMLDescripcion = "";
                         return;
                    }
                    double totalRecepcion = producto.RecepcionPrecio * producto.RecepcionCantidad;
                    double totalXML = producto.XMLCantidad * selectedProducto.PrecioUnitario;
                    if (!EstaDentroToleranciaMenor(totalRecepcion, totalXML))
                    {
                         errorMessage = $"El producto [{selectedProducto.Id}] no se puede seleccionar ya que el total de {totalXML.ToString("F2")} esta fuera del rango de tolerancia del total de {totalRecepcion.ToString("F2")} de la recepción ";
                         producto.XMLSKU = null;
                         producto.PrevioXMLSKU = null;
                         producto.XMLCantidad = 0;
                         producto.XMLPrecio = 0;
                         producto.XMLDescripcion = "";
                         return;
                    }
                    selectedProducto.CantidadDisponible -= producto.XMLCantidad;
               }
               finally
               {
                    await UpdateImports();
                    DisabledSave();
                    StateHasChanged();
               }

          }
          private async Task OnXMLSKUChanged(object value, Producto producto)
          {
               try
               {
                    errorMessage = "";
                    XMLOrderDetail? selectedProducto;
                    producto.XMLCantidad = 0; // Resetear XMLCantidad si se deselecciona
                    producto.XMLPrecio = 0; // Resetear XMLPrecio
                    producto.XMLDescripcion = "";
                    if (value == null)
                    {
                         selectedProducto = detailsXml.FirstOrDefault(p => p.Id == Convert.ToString(producto.PrevioXMLSKU));
                         if (selectedProducto != null)
                         {
                              selectedProducto.CantidadDisponible = selectedProducto.Cantidad;
                         }
                         producto.XMLSKU = null;
                         producto.PrevioXMLSKU = null;
                         return;
                    }
                    selectedProducto = detailsXml.FirstOrDefault(p => p.Id == Convert.ToString(value));
                    if (selectedProducto == null)
                    {
                         producto.XMLSKU = null;
                         producto.PrevioXMLSKU = null;
                         return;
                    }
                    double cantidad = selectedProducto.CantidadDisponible;
                    if (selectedProducto.CantidadDisponible > producto.RecepcionCantidad)
                         cantidad = producto.RecepcionCantidad;
                    double totalRecepcion = producto.RecepcionPrecio * producto.RecepcionCantidad;
                    double totalXML = cantidad * selectedProducto.PrecioUnitario;
                    if (!EstaDentroToleranciaMenor(totalRecepcion, totalXML))
                    {
                         errorMessage = $"El producto [{selectedProducto.Id}] no se puede seleccionar ya que el total de {totalXML.ToString("F2")} esta fuera del rango de tolerancia del total de {totalRecepcion.ToString("F2")} de la recepción ";
                         producto.XMLSKU = null;
                         producto.PrevioXMLSKU = null;
                         return;
                    }
                    selectedProducto.CantidadDisponible -= cantidad;
                    producto.PrevioXMLSKU = selectedProducto.Id;
                    producto.XMLCantidad = cantidad;
                    producto.XMLPrecio = selectedProducto.PrecioUnitario; // Asignar precio del producto seleccionado
                    producto.XMLDescripcion = selectedProducto.Descripcion;
               }
               finally
               {
                    await UpdateImports();
                    DisabledSave();
                    StateHasChanged();
               }

          }

          private async Task OnValueChanged(double value, Producto producto)
          {
               try
               {
                    if (value > producto.RecepcionCantidad) // Verifica si el valor alcanza el máximo
                    {
                         errorMessage = $"La cantidad ingresada ({value:F3}) es mayor a la cantidad disponible ({producto.RecepcionCantidad:F3}) de la recepción ";
                         return;
                    }
                    var selectedProducto = detailsXml.FirstOrDefault(p => p.Id == Convert.ToString(producto.XMLSKU));
                    if (selectedProducto == null)
                    {
                         errorMessage = $"Se tiene que seleccionar un No Identificación antes de mover la cantidad";
                         return;
                    }
                    double totalRecepcion = producto.RecepcionCantidad * producto.RecepcionPrecio;
                    double totalXML = value * selectedProducto.PrecioUnitario;
                    if (!EstaDentroToleranciaMenor(totalRecepcion, totalXML) )
                    {

                         errorMessage = $"La cantidad ingresada ({value:F3}) no se puede seleccionar ya que el total de {String.Format(cultureInfo, formatNumeric, totalXML)} esta fuera del rango de tolerancia del total de {String.Format(cultureInfo, formatNumeric, totalRecepcion)} de la recepción ";
                         //producto.XMLCantidad += diff;
                         return;
                    }
                    if (selectedProducto.CantidadDisponible > 0 && Math.Abs(producto.XMLCantidad - value) > selectedProducto.CantidadDisponible) // Verifica si el valor alcanza del xml disponible
                    {
                         errorMessage = $"La cantidad ingresada ({value:F3}) es mayor a la cantidad disponible ( {selectedProducto.CantidadDisponible:F3}) en el XML";
                         return;
                    }
                    double diff = producto.RecepcionCantidad - producto.XMLCantidad;

                    selectedProducto.CantidadDisponible += (producto.XMLCantidad - value);
                    producto.XMLCantidad = value;
               }
               finally
               {
                    await UpdateImports();
                    DisabledSave();
                    StateHasChanged();
               }
          }
          private void DisabledSave()
          {
               disabledSave = false;
               if (products.Where(x => string.IsNullOrEmpty(x.XMLSKU)).Any())
                    disabledSave = true;
          }
          private async Task AutomaticUpdateItems()
          {
               try
               {
                    LoadXmlData();

                    var dataproducts = await OrderServices.EquateElements(detailsXml.ConvertObjectToJson(), detailsOrders.ConvertObjectToJson());
                    products = dataproducts?.OrderBy(o => o.RecepcionDescripcion).ToList();

                    foreach (var product in products.Where(x => x.XMLSKU != ""))
                    {
                         await OnXMLSKUAutomaticChanged(product.XMLSKU, product);
                    }
                    await productData.Reload();
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
          }
          /// <summary>
          /// Handler del click del botón Guardar con protección anti-doble-click.
          /// Previene que se creen múltiples registros en BD cuando el usuario hace click múltiple.
          /// </summary>
          private async Task HandleSaveClick()
          {
               // Protección 1: Si ya está procesando, ignorar click
               if (isSave)
               {
                    return; // Click ignorado silenciosamente
               }

               // Protección 2: Deshabilitar INMEDIATAMENTE antes de await
               isSave = true;
               disabledSave = true;
               disabledSelect = true;

               // Forzar actualización UI ANTES de proceder
               StateHasChanged();

               // Pequeño delay para que UI se actualice visualmente
               await Task.Delay(50); // 50ms suficiente para renderizar

               // Ahora sí ejecutar el guardado
               await Save();
          }

          /// <summary>
          /// Método Save() - Ya no maneja flags de habilitación, solo lógica de negocio.
          /// Los flags son manejados por HandleSaveClick() para prevenir doble-click.
          /// </summary>
          private async Task Save()
          {
               try
               {
                    errorMessage = "";
                    if (products.Where(x => string.IsNullOrEmpty(x.XMLSKU)).Any())
                    {
                         errorMessage = "Todas las filas deben estar mapeadas";
                         return;
                    }
                    // Habilita el botón Guardar si todos los productos cumplen condiciones
                    await UpdateImports();
                    if (!EstaDentroToleranciaMenor(subTotalRecepcion, subTotalXML))
                    {
                         errorMessage = $"El total de la comparación {String.Format(cultureInfo, formatNumeric, subTotalXML)} esta fuera del rango de tolerancia del total de {String.Format(cultureInfo, formatNumeric, subTotalRecepcion)} de la recepción";
                         return;
                    }
                    var result = await SapServices.SendSapInvoice(dataInvoice, products);
                    if (!result.Result)
                    {
                         errorMessage = result.Message;
                         return;
                    }
                    successMessage = result.Message;
                    var resultDialog = await DialogService.Alert(result.Message, "Creación de factura en SAP", new AlertOptions() { OkButtonText = "Aceptar" });
                    Navigation.NavigateTo($"/orders");
               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }
               finally
               {
                    isSave = false;
                    disabledSave = false;
                    disabledSelect = false;
                    StateHasChanged();
               }
          }
          private void Close()
          {
               Navigation.NavigateTo($"/orders");
          }
          /// <summary>
          /// Valida si el precio de la factura está dentro del rango de tolerancia permitido.
          /// MODIFICADO 07/09/2025: Se eliminó la restricción del límite inferior para permitir
          /// facturas con descuentos ilimitados, ya que estos representan ahorros para la empresa.
          /// MODIFICADO 17/10/2025: Se agregó validación especial para bonificaciones (precio OC = $0.00).
          /// Cuando la OC tiene precio $0.00 (bonificación), se permite facturar hasta $0.10 como precio simbólico
          /// para cumplir con requerimientos del SAT que no permiten facturas con líneas de $0.00.
          /// SAP MIRO maneja internamente las variaciones de precio como parte del proceso estándar.
          /// </summary>
          /// <param name="cantidad1">Total de la recepción (precio OC × cantidad)</param>
          /// <param name="cantidad2">Total de la factura (precio XML × cantidad)</param>
          /// <returns>True si está dentro de tolerancia, False si excede el límite</returns>
          public bool EstaDentroToleranciaMenor(double cantidad1, double cantidad2)
          {
               // CASO ESPECIAL: Bonificaciones con precio $0.00 en OC
               // Permite que el proveedor facture con precio simbólico (máximo $0.10)
               // Esto es necesario porque algunos PACs/SAT no permiten líneas con importe $0.00
               if (cantidad1 == 0.00)
               {
                    // Si la OC es $0.00 (bonificación), permitir hasta $0.10 en la factura
                    return cantidad2 <= MAX_PRECIO_BONIFICACION;
               }

               // CASO NORMAL: Validación de tolerancia estándar
               double diferencia = Math.Min(toleranceValue, cantidad1 * (tolerancePercentage / 100));
               double limiteSuperior = cantidad1 + diferencia;

               // Solo validar límite superior para proteger contra sobrecostos
               // Los precios menores (descuentos) siempre se permiten por beneficio empresarial
               return cantidad2 <= limiteSuperior;
          }
          public bool EsDentroDeToleranciaPorValor(double cantidad1, double cantidad2)
          {
               double diferencia = Math.Abs(cantidad1 - cantidad2);
               return diferencia <= toleranceValue;
          }

          public bool EsDentroDeToleranciaPorPorcentaje(double cantidad1, double cantidad2)
          {
               double toleranciaCalculada = cantidad1 * (tolerancePercentage / 100);
               double limiteInferior = cantidad1 - toleranciaCalculada;
               double limiteSuperior = cantidad1 + toleranciaCalculada;
               return cantidad2 >= limiteInferior && cantidad2 <= limiteSuperior;
          }
     }
}

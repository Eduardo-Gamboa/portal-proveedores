using Newtonsoft.Json;
using SupplierPortal.Abstractions.Enumerations;
using SupplierPortal.Abstractions.Helpers;
using SupplierPortal.Abstractions.Interfaces;
using SupplierPortal.Abstractions.Models;
using SupplierPortal.Email.Interfaces;
using SupplierPortal.Email.Models;
using SupplierPortal.Email.Services;
using SupplierPortal.HttpSap.Models;
using System;
using System.Data;

namespace SupplierPortal.Core.Services
{
     /// <summary>
     /// Implementación del servicio para SAP
     /// </summary>
     /// <seealso cref="SupplierPortal.Abstractions.Interfaces.ISapService" />
     internal class SAPService : ISapService
     {
          readonly IPurchaseOrdersService _purchaseOrdersService;
          readonly IGoodReceiptsService _receiptsService;
          readonly IBusinessPartnerServices _businessPartnerService;
          readonly IDbConnectContext _dbConnectContext;
          readonly IAccountService _accountService;
          readonly IOrderServices _orderServices;
          readonly IMIROServices _mIROServices;
          readonly IPaymentsServices _paymentServices;
          readonly IDataSettingsServices _settingsServices;
          readonly IEmailService _emailServices;
          private readonly TemplateRendererService _templateRendererService;
          /// <summary>
          /// Inicializa una nueva instancia de <see cref="SAPService"/>
          /// </summary>
          /// <param name="dbConnectContext">Conexión a la base de datos</param>
          /// <param name="purchaseOrdersService">Servicio order de compra.</param>
          public SAPService(IDbConnectContext dbConnectContext
              , IPurchaseOrdersService purchaseOrdersService
              , IBusinessPartnerServices businessPartnerService
              , IAccountService accountService
              , IOrderServices orderServices
              , IGoodReceiptsService receiptsService
              , IMIROServices mIROServices
              , IPaymentsServices paymentServices
              , IDataSettingsServices settingsServices
              , IEmailService emailServices, TemplateRendererService templateRendererService)
          {
               this._purchaseOrdersService = purchaseOrdersService;
               _businessPartnerService = businessPartnerService;
               this._dbConnectContext = dbConnectContext;
               _accountService = accountService;
               _orderServices = orderServices;
               _receiptsService = receiptsService;
               _mIROServices = mIROServices;
               _settingsServices = settingsServices;
               _paymentServices = paymentServices;
               _emailServices = emailServices;
               _templateRendererService = templateRendererService;
          }

          /// <summary>
          /// Obtiene una factura desde el API en base al UUID
          /// </summary>
          /// <param name="uuid"></param>
          /// <returns></returns>
          public async Task<List<SAPInvoice>> GetInvoice(string uuid)
          {
               var data = await _mIROServices.GetInvoice(uuid);
               if (!data.Result)
                    return new List<SAPInvoice>();
               var invoices = await GetInvoiceData(data.Data);
               if (invoices == null)
                    return new List<SAPInvoice>();
               return invoices;
          }

          /// <summary>
          /// Obtiene las notas de credito desde el API MIRO
          /// </summary>
          /// <param name="uuid"></param>
          /// <returns></returns>
          public async Task<List<SAPInvoice>> GetInvoicesReferences(string uuid)
          {
               var data = await _mIROServices.GetInvoiceReferences(uuid);
               if (!data.Result)
                    return new List<SAPInvoice>();
               var invoices = await GetInvoiceData(data.Data);
               if (invoices == null)
                    return new List<SAPInvoice>();
               return invoices;
          }

          /// <summary>
          /// Obtiene las facturas desde SAP
          /// </summary>
          /// <param name="filter"></param>
          /// <returns></returns>
          public async Task<List<SAPInvoice>> GetInvoices(InvoicesFilterModel filter)
          {
               var user = await _accountService.GetUser();
               if (user == null)
                    return [];
               List<SAPInvoice>? invoices = new List<SAPInvoice>();
               if (user.RolId == (int)RolType.Proveedor)
               {
                    var data = await _mIROServices.GetInvoicesBySupplierAndFilter(user.Usuario, filter); //filtro del proveedor
                    if (!data.Result)
                         return new List<SAPInvoice>();
                    invoices = await GetInvoiceData(data.Data);
                    invoices = invoices.Where(x => x.Proveedor == user.Usuario).ToList();
               }
               else
               {
                    var data = await _mIROServices.GetInvoicesBySupplierAndFilter(filter.Supplier, filter); //filtros administrador
                    if (!data.Result)
                         return new List<SAPInvoice>();
                    invoices = await GetInvoiceData(data.Data);
                    invoices = invoices.Where(x => x.Proveedor == filter.Supplier).ToList ();
               }
               if (invoices == null)
                    return new List<SAPInvoice>();
               //aplicamos filtro por linq
               if (!string.IsNullOrEmpty(filter.NoReference))
                    invoices = invoices?.Where(o => o.NoReferencia.Contains(filter.NoReference, StringComparison.OrdinalIgnoreCase)).ToList();
               if (filter.Status != null && filter.Status.Count > 0)
                    invoices = invoices?.Where(o => filter.Status.Contains(o.Estado)).ToList();
               if (!string.IsNullOrEmpty(filter.Uuid))
                    invoices = invoices?.Where(o => o.UUID.Contains(filter.Uuid, StringComparison.OrdinalIgnoreCase)).ToList();
               if (string.IsNullOrEmpty(filter.Uuid) && string.IsNullOrEmpty(filter.NoReference) )
                    invoices = invoices?.Where(o => o.FechaEmision >= filter.StartDate && o.FechaEmision < Convert.ToDateTime (filter.EndDate).AddDays(1)).ToList();

               return invoices;
          }

          /// <summary>
          /// Obtiene los pagos de una factura en base al numero de factura
          /// </summary>
          /// <param name="documentId"></param>
          /// <returns></returns>
          public async Task<SAPPayment?> GetPaymentInvoices(string documentId)
          {
               var user = await _accountService.GetUser();
               if (user == null)
                    return null;
               List<SAPPayment>? invoices = new List<SAPPayment>();
               if (user.RolId == (int)RolType.Proveedor)
               {
                    var data = await _paymentServices.GetPaymentsBySupplier(user.Usuario, documentId); //filtro del proveedor
                    if (!data.Result)
                         return null;
                    invoices = GetPaymentInvoiceData(data.Data.Result);
               }
               else
               {
                    var data = await _paymentServices.GetPaymentsBySupplier("", documentId); //filtros administrador
                    if (!data.Result)
                         return null;
                    invoices = GetPaymentInvoiceData(data.Data.Result);
               }
               if (invoices == null)
                    return null;
               SAPPayment? invoice = invoices.FirstOrDefault();
               if (invoice == null || string.IsNullOrEmpty(invoice.DocumentoRelacionado))
                    throw new Exception("La factura no tiene algún documento contable asociado (pago)");
               var data1 = await _paymentServices.GetPaymentsByAccountingDocument(invoice.Proveedor, invoice.DocumentoRelacionado); //filtros administrador
               if (!data1.Result)
                    return null;
               if(!string.IsNullOrEmpty (data1.Data.MessageIDCPI))
                    throw new Exception($"{data1.Data.MessageIDCPI}-{data1.Data.Error}");
               invoices = GetPaymentInvoiceData(data1.Data.Result);
               return invoices?.FirstOrDefault();
          }

          /// <summary>
          /// Obtiene los pagos de una factura en base al modelo de filtros
          /// </summary>
          /// <param name="filter"></param>
          /// <returns></returns>
          public async Task<List<SAPPayment>> GetPaymentInvoices(PaymentsInvoicesFilterModel filter)
          {
               var user = await _accountService.GetUser();
               if (user == null)
                    return [];
               List<SAPPayment>? invoices = new List<SAPPayment>();
               if (user.RolId == (int)RolType.Proveedor)
               {
                    var data = await _paymentServices.GetPaymentsBySupplierAndFilter(user.Usuario, filter); //filtro del proveedor
                    if (!data.Result)
                         return new List<SAPPayment>();
                    invoices = GetPaymentInvoiceData(data.Data.Result);
               }
               else
               {
                    var data = await _paymentServices.GetPaymentsBySupplierAndFilter(filter.Supplier, filter); //filtros administrador
                    if (!data.Result)
                         return new List<SAPPayment>();
                    invoices = GetPaymentInvoiceData(data.Data.Result);
               }
               if (invoices == null)
                    return new List<SAPPayment>();
               return invoices;
          }

          /// <summary>
          /// Obtener las ordenes de comprass
          /// </summary>
          /// <returns></returns>
          public async Task<IEnumerable<SAPOrder>> GetOrders(OrderFilterModel filter)
          {
               var user = await _accountService.GetUser();
               if (user == null)
                    return [];
               IEnumerable<SAPOrder>? orders = new List<SAPOrder>();
               if (user.RolId == (int)RolType.Proveedor)
               {
                    var data = await _purchaseOrdersService.GetOrdersBySupplierAndFilter(user.Usuario, filter); //filtro del proveedor
                    if (!data.Result)
                         return new List<SAPOrder>();
                    orders = await GetOrderData(data.Data);
               }
               else
               {
                    var data = await _purchaseOrdersService.GetOrdersBySupplierAndFilter(filter.Supplier, filter); //filtros administradir
                    if (!data.Result)
                         return new List<SAPOrder>();
                    orders = await GetOrderData(data.Data);
               }
               if (orders == null)
                    return new List<SAPOrder>();
               //aplicamos filtro por linq
               if (filter.NoOrder != null)
               {
                    return orders;
               }
               if (filter.Plaza != null && filter.Plaza.Count > 0)
                    orders = orders?.Where(o => filter.Plaza.Contains(o.Plaza));
               if (filter.Status != null && filter.Status.Count > 0)
                    orders = orders?.Where(o => filter.Status.Contains(o.Estado));
               if (!string.IsNullOrEmpty(filter.OrderType))
                    orders = orders?.Where(o => o.TipoOrden == filter.OrderType);
               return orders;
          }

          /// <summary>
          /// Obtiene una orden de compra
          /// </summary>
          /// <param name="noOrder"></param>
          /// <param name="branch"></param>
          /// <returns></returns>
          public async Task<SAPOrder> GetOrder(string noOrder, string branch)
          {
               var data = await _purchaseOrdersService.GetOrderDetails(noOrder, branch); //filtro del proveedor
               if (!data.Result)
                    return new SAPOrder();
               var orders = await GetOrderData(data.Data);
               return orders.FirstOrDefault();
          }

          /// <summary>
          /// Gets the order details.
          /// </summary>
          /// <param name="noOrder">The no order.</param>
          /// <returns></returns>
          public async Task<List<SAPOrderDetail>?> GetOrderDetails(string noOrder, string branch)
          {
               var data = await _purchaseOrdersService.GetOrderDetails(noOrder, branch); //filtro del proveedor
               if (!data.Result)
                    return new List<SAPOrderDetail>();
               return GetDetails(data.Data.Result);
          }

          /// <summary>
          /// Gets the order details.
          /// </summary>
          /// <param name="orders">The orders.</param>
          /// <returns></returns>
          public async Task<List<SAPReceiptDetail>?> GetOrderDetailsComparisonData(List<SAPOrder> orders, string tipoOrden)
          {
               var orderDetails = await GetOrderDetails(orders);
               //solo tratamos las no facturadas en el lado de la orden
               orderDetails = orderDetails.Where(x => !x.Facturada).ToList();
               // Obtener recepciones ya facturadas para filtrarlas
               var invoicedReceipts = await GetInvoicedReceipts(orders);

               var receiptDetails = await GetReceiptsDetails(orders, tipoOrden, invoicedReceipts);

               var resultado = from receipt in receiptDetails
                               join order in orderDetails on new { receipt.NoOrden, receipt.Sucursal, receipt.DocumentoId } equals new { order.NoOrden, order.Sucursal, order.DocumentoId }
                               select new SAPReceiptDetail
                               {
                                    NoOrden = receipt.NoOrden,
                                    Sucursal = receipt.Sucursal,
                                    DocumentoId = receipt.DocumentoId,
                                    NumeroEntrada = receipt.NumeroEntrada,
                                    Proveedor = receipt.Proveedor,
                                    EjercicioFiscal = receipt.EjercicioFiscal,
                                    FechaCreacion = receipt.FechaCreacion,
                                    TextoDocumento = receipt.TextoDocumento,
                                    Referencia = receipt.Referencia,
                                    NoPartida = receipt.NoPartida,
                                    IdMaterial = receipt.IdMaterial,
                                    AlmacenEntrada = receipt.AlmacenEntrada,
                                    Lote = receipt.Lote,
                                    CantidadEntrada = receipt.CantidadEntrada,
                                    TipoMovimiento = receipt.TipoMovimiento,
                                    UnidadMedida = receipt.UnidadMedida,
                                    CodigoImpuesto = order.CodigoImpuesto,
                                    CodigoEmpresa = order.CodigoEmpresa,
                                    SKU = order.SKU,
                                    Descripcion = order.Descripcion,
                                    Cantidad = receipt.CantidadEntrada,
                                    PrecioUnitario = order.PrecioUnitario,
                                    PrecioNeto = order.PrecioNeto,
                               };

               var resultadoList = resultado.ToList();

               return resultadoList;
          }
          private async Task<List<SAPOrderDetail>?> GetOrderDetails(List<SAPOrder> orders)
          {
               var data = await _purchaseOrdersService.GetOrderDetails(orders.Select(p => (p.NoOrden, p.Sucursal)).ToList()); //filtro del proveedor
               if (!data.Result)
                    return new List<SAPOrderDetail>();
               return GetDetails(data.Data.Result);
          }

          /// <summary>
          /// Obtiene las recepciones ya facturadas para las órdenes especificadas.
          /// Implementa degradación graceful: si falla, retorna lista vacía sin interrumpir el flujo.
          /// </summary>
          /// <param name="orders">Lista de órdenes de compra</param>
          /// <returns>Lista de claves de recepciones ya facturadas</returns>
          private async Task<List<InvoicedReceiptKey>> GetInvoicedReceipts(List<SAPOrder> orders)
          {
               try
               {
                    var orderNumbers = orders.Select(o => o.NoOrden).Distinct().ToList();

                    if (!orderNumbers.Any())
                         return new List<InvoicedReceiptKey>();

                    System.Diagnostics.Debug.WriteLine($"[SAP-SERVICE] >>> Obteniendo recepciones ya facturadas para {orderNumbers.Count} orden(es)...");
                    var invoicedReceipts = await _orderServices.GetInvoicedReceiptsByOrders(orderNumbers);

                    System.Diagnostics.Debug.WriteLine($"[SAP-SERVICE] >>> Recepciones ya facturadas: {invoicedReceipts?.Count ?? 0}");
                    return invoicedReceipts ?? new List<InvoicedReceiptKey>();
               }
               catch (Exception ex)
               {
                    System.Diagnostics.Debug.WriteLine($"[SAP-SERVICE] Error en GetInvoicedReceipts: {ex.Message}");
                    return new List<InvoicedReceiptKey>(); // Graceful degradation
               }
          }

          private async Task<List<SAPReceiptDetail>> GetReceiptsDetails(
               List<SAPOrder> orders,
               string tipoOrden,
               List<InvoicedReceiptKey>? invoicedReceipts = null)
          {
               var receiptParams = orders.Select(p => (p.NoOrden, p.Sucursal)).ToList();
               var data = await _receiptsService.GetReceiptDetails(receiptParams);

               if (!data.Result || data.Data?.Result == null)
                    return new List<SAPReceiptDetail>();

               // Definir las reglas de filtrado
               var movementType = tipoOrden switch
               {
                    "NB"  => "101",
                    "NB2" => "161",
                    _ => null
               };

               if (movementType == null)
                    return new List<SAPReceiptDetail>();

               var allReceipts = data.Data.Result
                   .Where(x => x.GoodsMovementType == movementType)
                   .Select(MapToReceiptDetail)
                   .ToList();

               // Filtrar recepciones ya facturadas si se proporcionaron
               // dentro del sistema
               if (invoicedReceipts?.Any() == true)
               {
                    var filteredReceipts = allReceipts
                        .Where(receipt =>
                            !invoicedReceipts.Any(invoiced =>
                                string.Equals(invoiced.NumeroEntrada?.Trim(), receipt.NumeroEntrada?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                string.Equals(invoiced.EjercicioFiscal?.Trim(), receipt.EjercicioFiscal?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                string.Equals(invoiced.NoPartida?.Trim(), receipt.NoPartida?.Trim(), StringComparison.OrdinalIgnoreCase)
                            )
                        )
                        .ToList();

                    System.Diagnostics.Debug.WriteLine($"[SAP-SERVICE] [GetReceiptsDetails] RESUMEN DE FILTRADO:");
                    System.Diagnostics.Debug.WriteLine($"  Total de SAP: {allReceipts.Count} recepciones");
                    System.Diagnostics.Debug.WriteLine($"  Ya facturadas: {invoicedReceipts.Count} recepciones");
                    System.Diagnostics.Debug.WriteLine($"  Pendientes (filtradas): {filteredReceipts.Count} recepciones ✅");

                    return filteredReceipts;
               }

               System.Diagnostics.Debug.WriteLine($"[SAP-SERVICE] [GetReceiptsDetails] Sin filtrado - Recepciones: {allReceipts.Count}");
               return allReceipts;
          }

          private SAPReceiptDetail MapToReceiptDetail(GoodReceiptResult receipt)
          {
               return new SAPReceiptDetail
               {
                    NoOrden = receipt.PurchaseOrder,
                    Sucursal = receipt.Plant,
                    DocumentoId = receipt.PurchaseOrderItem,
                    NumeroEntrada = receipt.MaterialDocument,
                    Proveedor = receipt.Supplier,
                    EjercicioFiscal = receipt.MaterialDocumentYear,
                    FechaCreacion = receipt.CreationDate,
                    TextoDocumento = receipt.MaterialDocumentHeaderText,
                    Referencia = receipt.ReferenceDocument,
                    NoPartida = receipt.MaterialDocumentItem,
                    IdMaterial = receipt.Material,
                    AlmacenEntrada = receipt.StorageLocation,
                    Lote = receipt.Batch,
                    CantidadEntrada = receipt.QuantityInEntryUnit,
                    TipoMovimiento = receipt.GoodsMovementType,
                    UnidadMedida = receipt.EntryUnit,
               };
          }        

          /// <summary>
          /// Sends the sap invoice.
          /// </summary>
          /// <returns></returns>
          /// <exception cref="NotImplementedException"></exception>
          public async Task<GenericResponse> SendSapInvoice(InvoiceResponse dataInvoice, List<Producto> products)
          {
               try
               {
                    spValidateUUID sp = new spValidateUUID(_dbConnectContext)
                    {
                         UUID = dataInvoice.Comprobante.Complemento.TimbreFiscalDigital.UUID
                    };
                    var result = await sp.GetData<GenericResponse>();
                    if (result == null)
                         return new InvoiceResponse($"{sp.GetErrors()}");
                    //Guardamos los datos de la comparacion
                    var resultData = await _orderServices.SaveEquateElements(dataInvoice, products);
                    //Creamos la factura
                    var responseInvoice = await SendInvoice(resultData.FacturaId, dataInvoice, products);
                    if (!responseInvoice.Result)
                         return new GenericResponse(responseInvoice.Message);
                    //Si se creo correctamente la factura actualizamos y guardamos las facturas
                    return await _orderServices.UpdateEquateElements(resultData.FacturaId, responseInvoice, dataInvoice);
               }
               catch (Exception ex)
               {
                    return new GenericResponse(ex.Message);
               }
          }

          private async Task<InvoiceDataResponse> SendInvoice(int facturaId, InvoiceResponse dataInvoice, List<Producto> products)
          {
               if (string.IsNullOrEmpty(dataInvoice.Comprobante.Serie))
                    dataInvoice.Comprobante.Serie = "F";
               DateTime date = DateTime.Now;
               string reference = string.Join(',', dataInvoice.ReceiptDetails.Select(x => x.NoOrden).ToHashSet());
               var unidades = await _settingsServices.GetCombo("UnidadesMedida");
               if (reference.Length > 18)
                    reference = reference.Substring(0, 18);
               int item = 1;
               bool tieneRetencines = dataInvoice.Comprobante.Impuestos != null && dataInvoice.Comprobante.Impuestos.Retenciones != null && dataInvoice.Comprobante.Impuestos.Retenciones.Count > 0;
               decimal totalTraslados = dataInvoice.Comprobante.Impuestos != null && dataInvoice.Comprobante.Impuestos.Retenciones != null && dataInvoice.Comprobante.Impuestos.Traslados != null && dataInvoice.Comprobante.Impuestos.Retenciones.Count > 0 && dataInvoice.Comprobante.Impuestos.Traslados.Count > 0  ? dataInvoice.Comprobante.Impuestos.TotalImpuestosTrasladados: 0;
               string? invoiceReference = null;
               string? invoiceReferenceFiscalYear = null;
               if (dataInvoice.EsNotaCredito)
               {
                    if (dataInvoice.Comprobante.CfdiRelacionados == null || !dataInvoice.Comprobante.CfdiRelacionados.CfdiRelacionado.Any())
                         return new InvoiceDataResponse() { Result = false, Message = "El documento no cuenta con la factura relacionada para la nota de crédito." };
                    var invoice = await _mIROServices.GetInvoice(dataInvoice.Comprobante.CfdiRelacionados.CfdiRelacionado[0].UUID);
                    if (!invoice.Result || invoice.Data == null || invoice.Data.Result == null || invoice.Data.Result.Count == 0)                         
                         return new InvoiceDataResponse() { Result = false, Message = "No se encontró la factura relacionada para la nota de crédito." };
                    invoiceReference = invoice.Data.Result[0].SupplierInvoice;
                    invoiceReferenceFiscalYear = invoice.Data.Result[0].FiscalYear;
               }
               var request = new MIRORequest
               {
                    CompanyCode = dataInvoice.ReceiptDetails.First().CodigoEmpresa, //Indica la sociedad (debe ser la misma de la OC) 
                    DocumentDate = date, //Fecha de creación de factura 
                    PostingDate = date, //Fecha de creación de factura 
                    SupplierInvoiceIDByInvcgParty = $"{dataInvoice.Comprobante.Serie}-{dataInvoice.Comprobante.Folio}",//Concatenación de serie y                 folio de CFDI
                    DocumentCurrency = "MXN", //Moneda de documento. Siempre ‘MXN’ 
                    InvoiceGrossAmount = tieneRetencines ? $"{dataInvoice.Comprobante.SubTotal + totalTraslados:F2}" : $"{dataInvoice.Comprobante.Total:F2}",//Importe total 
                    DocumentHeaderText = $"{facturaId}",       //DocumentHeaderText = "", //opcional
                    DueCalculationBaseDate = date, //Se coloca la misma fecha de documento(DocumentDate)
                    AccountingDocumentType = "RE",//Colocar siempre valor ‘RE’
                    AssignmentReference = reference,//Se puede colocal el No. Documento de OC
                    SupplierPostingLineItemText = "Portal de Proveedores",  //SupplierPostingLineItemText = "", //opcional
                    TaxIsCalculatedAutomatically = true, //se marca siempre como ‘true’ 
                    SupplierInvoiceIsCreditMemo = dataInvoice.EsNotaCredito ? "X" : null, //Siempre X, Es nota de crédito
                    InvoiceReference = invoiceReference, //Numero de documento contable de la factura
                    InvoiceReferenceFiscalYear = invoiceReferenceFiscalYear, //Año fiscal
                    TaxDeterminationDate = date, //Se coloca misma fecha de contabilización
                    JrnlEntryCntrySpecificRef1 = $"{dataInvoice.Comprobante.Complemento.TimbreFiscalDigital.UUID.ToUpper()}", //colocar el UUID del CFDI                 
                    ToSuplrInvcItemPurOrdRef = new MIROToSuplrInvcItemPurOrdRef()
                    {
                         Results = dataInvoice.ReceiptDetails.Select(x => new MIROResult()
                         {
                              SupplierInvoiceItem = item++.ToString().PadLeft(6, '0'), //Número consecutivo de posición de partida.Utilizar 6 dígitos y colocar ceros a la izquierda
                              PurchaseOrder = x.NoOrden, //No. Documento de orden de compra
                              PurchaseOrderItem = x.DocumentoId.PadLeft(4, '0'), //Colocar el número de partida de la orden de compra. Utilizar 4 dígitosy colocar ceros a la izquierda.
                              ReferenceDocument = x.NumeroEntrada, //No. Documento de entrada de inventario.
                              ReferenceDocumentFiscalYear = x.EjercicioFiscal, //Ejercicio de documento de entrada
                              ReferenceDocumentItem = x.NoPartida, //Número de posición de documento de entrada. No necesita rellenar ceros
                              TaxCode = x.CodigoImpuesto, //Clave de impuesto de partida.Este se obtiene de la orden de compra.
                              QuantityInPurchaseOrderUnit = $"{x.CantidadEntrada:F3}", //Cantidad de entrada de la orden de compra. Este valor se obtiene de la entrada
                              PurchaseOrderQtyUnitISOCode = unidades.Where(u => u.Value == x.UnidadMedida).Select(v => v.Name).FirstOrDefault() != null ? unidades.Where(u => u.Value == x.UnidadMedida).Select(v => v.Name).First() : x.UnidadMedida, //Clave de unidad de medida estándar de SAP para la partida de artículo. De la unidad de medida de orden de compra se busca la clave equivalente.
                              DocumentCurrency = "MXN", //Se coloca misma moneda que encabezado.Siempre es valor MXN
                              SupplierInvoiceItemAmount = $"{x.PrecioUnitario * x.CantidadEntrada:F2}", //Importe sin impuesto de la partida. Valor calculado con PurchaseOrder.NetPriceAmount * GoodReceipt.QuantityInEntryUnit
                              SupplierInvoiceItemText = $"Factura de entrada {x.NumeroEntrada}-{x.NoPartida}", //SupplierInvoiceItemText = "",//Texto libre para posición
                              IsFinallyInvoiced = true
                         }).ToList()
                    },
                    ToSupplierInvoiceWhldgTax = tieneRetencines ? new MIROToSupplierInvoiceWhldgTax()
                    {
                         Results = dataInvoice.Comprobante.Impuestos.Retenciones.Select(x => new MIROTaxResult()
                         {
                              WithholdingTaxType = x.Impuesto == "001" ? dataInvoice.TaxDetails.TipoRetencionISR : dataInvoice.TaxDetails.TipoRetencionIVA, //importe base retencion (ISR), colocar la base cuando no correponda al subtotal de la factura y requiera ingresar manualmente (codigo M1,...)
                              DocumentCurrency = "MXN",//Se coloca misma moneda que encabezado.Siempre es valor MXN
                              WithholdingTaxCode = x.Impuesto == "001" ? dataInvoice.TaxDetails.CodigoISR : dataInvoice.TaxDetails.CodigoIVA, //resico (codigo A3 ....)
                              WithholdingTaxBaseAmount = $"{dataInvoice.Comprobante.SubTotal:F2}",//subtotal
                              ManuallyEnteredWhldgTaxAmount = $"{x.Importe:F2}", //importe retencion (cuanto se retubo), colocar el importe de la retención cuando se requera colocar manualmente
                              WhldgTaxIsEnteredManually = true, //importe retencion ingresado manualmente??, true. cuando se llene el campo importe retencion, sino colocar false
                              WhldgTaxBaseIsEnteredManually = true, //importe base retencion??, true, cuando se llene el campo importe base rentecion, sino colocar false
                         }).ToList()
                    } : null
               };
               var response = await _mIROServices.SetInvoice(request);
               spSetLogInvoiceData splog = new spSetLogInvoiceData(_dbConnectContext)
               {
                    FacturaId = facturaId,
                    Request = request.ConvertObjectToJson(),
                    Response = response.ConvertObjectToJson()
               };
               splog.Execute<dynamic>();
               if (!response.Result)
               {
                    var parameter = await _settingsServices.GetParameter("EmailInvoice");
                    var emailBody = await _templateRendererService.RenderViewToStringAsync(new ErrorInvoiceEmailTemplateModel
                    {
                         UUID = $"{dataInvoice.Comprobante.Complemento.TimbreFiscalDigital.UUID.ToUpper()}",
                         Orders = reference,
                         Request = request.ConvertObjectToJson(),
                         Response = response.ConvertObjectToJson()
                    });
                    var result = await _emailServices.SendMessageAsync(parameter?.Value, "Error al generar la factura en SAP", emailBody);
                    return new InvoiceDataResponse() { Result = response.Result, Message = string.Join(",", response.Errors) };
               }
               return new InvoiceDataResponse() { Result = response.Result, SupplierInvoice = response.Data.SupplierInvoice, Year = response.Data.FiscalYear };
          }
          private List<SAPOrderDetail> GetDetails(List<PurchaseResult> data)
          {
               // SOLUCIÓN: Agrupar Schedule Lines para evitar duplicación de líneas
               var groupedData = data.GroupBy(x => new {
                    x.PurchaseOrder,
                    x.PurchaseOrderItem
               });

               return groupedData.Select(group => {
                    var scheduleLines = group.ToList();
                    var firstItem = scheduleLines.First(); // Datos base del primer Schedule Line

                    // ESCENARIO 3: Calcular estado agregado correctamente
                    // La línea está "Completamente Entregada" solo si TODOS los Schedule Lines están entregados
                    var isCompletelyDelivered = scheduleLines.All(x => x.IsCompletelyDelivered == "true");

                    return new SAPOrderDetail
                    {
                         NoOrden = firstItem.PurchaseOrder,
                         CodigoEmpresa = firstItem.CompanyCode,
                         Sucursal = firstItem.Plant,
                         FechaCreacion = firstItem.PurchaseOrderDate,
                         DocumentoId = firstItem.PurchaseOrderItem,
                         SKU = firstItem.ManufacturerPartNmbr,
                         Descripcion = firstItem.PurchaseOrderItemText,
                         Cantidad = firstItem.OrderQuantity,
                         PrecioNeto = firstItem.NetAmount,
                         PrecioUnitario = (firstItem.NetPriceAmount / firstItem.NetPriceQuantity),

                         // ✅ SOLUCIÓN ESCENARIO 3: Estado calculado correctamente
                         EstadoOC = isCompletelyDelivered ? "true" : "false",

                         CodigoImpuesto = firstItem.TaxCode,
                         Facturada = firstItem.IsFinallyInvoiced,
                         Devolucion = firstItem.IsReturnsItem,
                         GrupoCompras = firstItem.PurchasingGroup,
                         Unidad = firstItem.PurchaseOrderQuantityUnit,
                         NoPartida = firstItem.PurchaseOrderItem,
                         NoPartidaText = firstItem.PurchaseOrderItemText,
                    };
               }).ToList();
          }

          /// <summary>
          /// Gets the order details reject.
          /// </summary>
          /// <param name="noOrder">The no order.</param>
          /// <param name="branch"></param>
          /// <param name="status"></param>
          /// <returns></returns>
          public async Task<List<SAPOrderDetail>> GetOrderDetailsReject(string noOrder, string branch, string? status, string? tipoOrden)
          {
               var orderDetails = await GetOrderDetails(noOrder, branch);
               if (orderDetails == null || orderDetails.Count == 0)
                    return [];
               var rejectData = await _orderServices.GetOrderDetails(noOrder, branch);
               if (status != "Abierto")
               {
                    var receiptDetails = await GetReceiptsDetails(noOrder, branch, tipoOrden); //filtro del proveedor
                    var resultado = from order in orderDetails
                                    join receipt in receiptDetails
                                    on new { order.NoOrden, order.Sucursal, order.DocumentoId } equals new { receipt.NoOrden, receipt.Sucursal, receipt.DocumentoId } into receiptCantidad
                                    from receipt in receiptCantidad.DefaultIfEmpty()
                                    select new SAPOrderDetail
                                    {
                                         NoOrden = order.NoOrden,
                                         CodigoEmpresa = order.CodigoEmpresa,
                                         Sucursal = order.Sucursal,
                                         FechaCreacion = order.FechaCreacion,
                                         DocumentoId = order.DocumentoId,
                                         SKU = order.SKU,
                                         Descripcion = order.Descripcion,
                                         Cantidad = order.Cantidad,
                                         PrecioNeto = order.PrecioNeto,
                                         PrecioUnitario = order.PrecioUnitario,
                                         EstadoOC = order.EstadoOC,
                                         CodigoImpuesto = order.CodigoImpuesto,
                                         Facturada = order.Facturada,
                                         Devolucion = order.Devolucion,
                                         GrupoCompras = order.GrupoCompras,
                                         Unidad = order.Unidad,
                                         CantidadRecepcionada = receipt?.CantidadEntrada ?? 0,
                                         NoPartida = order.NoPartida
                                    };
                    orderDetails = resultado.OrderBy(x => int.TryParse(x.DocumentoId, out var noPartida) ? noPartida : int.MaxValue).ToList();
               }
               foreach (var item in orderDetails)
               {
                    item.Estado = rejectData.Where(x => x.IdDocumento == item.DocumentoId).Select(y => y.MotivoRechazo).FirstOrDefault() == null ? "Activo" : "Rechazado";
               }
               return orderDetails;
          }

          private async Task<List<SAPReceiptDetail>?> GetReceiptsDetails(string noOrder, string branch, string tipoOrden)
          {
               var data = await _receiptsService.GetReceiptDetails(noOrder, branch); //filtro del proveedor
               if (!data.Result || data.Data == null)
                    return new List<SAPReceiptDetail>();
               var movementType = tipoOrden switch
               {
                    "NB" => "101",
                    "NB2" => "161",
                    _ => null
               };
               return data.Data.Result.Where(x => x.GoodsMovementType == movementType).Select(receipt => new SAPReceiptDetail
               {
                    NoOrden = receipt.PurchaseOrder,
                    Sucursal = receipt.Plant,
                    DocumentoId = receipt.PurchaseOrderItem,
                    NumeroEntrada = receipt.MaterialDocument,
                    Proveedor = receipt.Supplier,
                    EjercicioFiscal = receipt.MaterialDocumentYear,
                    FechaCreacion = receipt.CreationDate,
                    TextoDocumento = receipt.MaterialDocumentHeaderText,
                    Referencia = receipt.ReferenceDocument,
                    NoPartida = receipt.MaterialDocumentItem,
                    IdMaterial = receipt.Material,
                    AlmacenEntrada = receipt.StorageLocation,
                    Lote = receipt.Batch,
                    CantidadEntrada = receipt.QuantityInEntryUnit,
                    TipoMovimiento = receipt.GoodsMovementType,
                    UnidadMedida = receipt.EntryUnit,
               }).ToList();
          }
          /// <summary>
          /// Gets the business partner.
          /// </summary>
          /// <param name="filter">The filter.</param>
          /// <returns></returns>
          public async Task<List<SAPBusinessPartner>?> GetBusinessPartner(string filter)
          {
               var response = await _businessPartnerService.GetBusinessPartner(filter);
               return GetData(response.Data);
          }

          public async Task<List<SAPBusinessPartner>?> GetBusinessPartnerById(string Id)
          {
               var data = await _businessPartnerService.GetBusinessPartnerById(Id);
               return GetData(data.Data);
          }

          public async Task<List<SAPBusinessPartner>?> GetBusinessPartnerByType(string Id)
          {
               var data = await _businessPartnerService.GetBusinessPartnerByType(Id);
               return GetData(data.Data);
          }

          public async Task<List<SAPBusinessPartner>?> GetBusinessPartnerEmployees()
          {
               var data = await _businessPartnerService.GetBusinessPartnerEmployees();
               return GetData(data.Data);
          }

          public async Task<List<SAPBusinessPartner>?> GetBusinessPartnerSuppliners()
          {
               var data = await _businessPartnerService.GetBusinessPartnerSuppliners();
               return GetData(data.Data);
          }

          public async Task<List<SAPBusinessPartner>?> GetBusinessPartnerEnabledEmployees()
          {
               var data = await _businessPartnerService.GetBusinessPartnerEnabledEmployees();
               return GetData(data.Data);
          }

          public async Task<List<SAPBusinessPartner>?> GetBusinessPartnerEnabledSupliners()
          {
               var data = await _businessPartnerService.GetBusinessPartnerEnabledSupliners();
               return GetData(data.Data);
          }
          private List<SAPBusinessPartner>? GetData(BusinessPartner? data)
          {
               return data?.Result?.Select(x => new SAPBusinessPartner()
               {
                    Id = x.BusinessPartner,
                    BusinessName = x.BusinessPartnerFullName,
                    RFC = x.Taxt?.FirstOrDefault()?.BPTaxNumber,
                    Email = x.Mail?.FirstOrDefault()?.EmailAddress,
                    Enable = x.BusinessPartnerIsBlocked.ToBoolean(),
               }).ToList();
          }
          private async Task<List<SAPInvoice>> GetInvoiceData(GetMIROSupplierInvoicesResponse data)
          {
               spFilterInvoicesSAP sp = new spFilterInvoicesSAP(_dbConnectContext)
               {
                    Invoices = data.Result.ConvertObjectToJson()
               };
               var result = await sp.GetList<SAPInvoice>();
               return result;
          }
          private async Task<List<SAPOrder>> GetOrderData(PurchaseOrders data)
          {
               spFilterPurchaseOrderSAP sp = new spFilterPurchaseOrderSAP(_dbConnectContext)
               {
                    Orders = data.Result.ConvertObjectToJson()
               };
               var result = await sp.GetList<SAPOrder>();
               return result;
          }
          private List<SAPPayment>? GetPaymentInvoiceData(List<PaymentsResult>? data)
          {
               return data?.Select(invoice => new SAPPayment
               {
                    NumeroDocumento = invoice.AccountingDocument,
                    Ejercicio = invoice.FiscalYear,
                    CodigoRazonSocial = invoice.CompanyCode,
                    FechaContable = invoice.PostingDate,
                    TipoDocumento = invoice.AccountingDocumentType,
                    DocumentoRelacionado = invoice.ClearingAccountingDocument,
                    Proveedor = invoice.Supplier,
                    DocumentoMarketing = invoice.OriginalReferenceDocument,
                    Moneda = invoice.TransactionCurrency,
                    Importe = invoice.AmountInTransactionCurrency,
                    Pagocancelado = invoice.IsReversed,
                    PagoDeCancelación = invoice.IsReversal,
               }).ToList();
          }

          /// <summary>
          /// Obtiene los pagos de una factura dada
          /// </summary>
          /// <param name="invoice"></param>
          /// <returns></returns>
          public async Task<List<InvoicePaymentDetail>> GetInvoicePayments(SAPInvoice invoice)
          {
               GenericResult<Payments> docAccounting = await _paymentServices.GetInvoicePayments((invoice?.NoFactura ?? "") + invoice?.FechaEmision.Year ?? "", invoice.Proveedor);
               GenericResult<Payments>? payments = null;
               if (docAccounting?.Data?.Result?.Count > 0)
                    payments = await _paymentServices.GetPaymentsByAccountingDocument( invoice.Proveedor, docAccounting.Data.Result[0].ClearingAccountingDocument);
               if (payments?.Data?.Result?.Count > 0)
               {
                    payments.Data.Result[0].OriginalReferenceDocumentR = docAccounting.Data.Result[0].OriginalReferenceDocument;
                    var sp = new spGetPayments(_dbConnectContext)
                    {
                         JsonFacturas = invoice.ConvertObjectToJson(),
                         JsonComplementos = payments.Data.Result.ToArray().ConvertObjectToJson()
                    };
                    var result = await sp.GetList<InvoicePaymentDetail>();
                    return result ?? new List<InvoicePaymentDetail>();
               }
               return new List<InvoicePaymentDetail>();
          }
     }
}
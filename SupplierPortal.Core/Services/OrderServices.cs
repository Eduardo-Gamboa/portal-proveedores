using SupplierPortal.Abstractions.Enumerations;
using SupplierPortal.Abstractions.Helpers;
using SupplierPortal.Abstractions.Models;
using SupplierPortal.Abstractions.Models.CFDI;
using SupplierPortal.Email.Interfaces;
using SupplierPortal.Email.Models;
using SupplierPortal.Email.Services;
using System.Text;

namespace SupplierPortal.Core.Services
{
     internal class OrderServices : IOrderServices
     {
          private readonly IDbConnectContext _dbConnectContext;
          private readonly IEmailService _emailServices;
          private readonly IAccountService _AccountServices;
          private readonly IDataSettingsServices _dataSettingsServices;
          private readonly TemplateRendererService _templateRendererService;
          /// <summary>
          /// Inicializa una nueva instancia de <see cref="SAPService"/>
          /// </summary>
          /// <param name="dbConnectContext">Conexión a la base de datos</param>
          /// <param name="purchaseOrdersService">Servicio order de compra.</param>
          public OrderServices(IDbConnectContext dbConnectContext
              , IEmailService EmailServices
              , IDataSettingsServices dataSettings
              , IAccountService accountServices
              , TemplateRendererService templateRendererService)
          {
               _dbConnectContext = dbConnectContext;
               _emailServices = EmailServices;
               _dataSettingsServices = dataSettings;
               _templateRendererService = templateRendererService;
               _AccountServices = accountServices;
          }
          /// <summary>
          /// Equates the elements.
          /// </summary>
          /// <param name="factura">The factura.</param>
          /// <param name="orden">The orden.</param>
          /// <returns></returns>
          public async Task<List<Producto>?> EquateElements(string factura, string orden)
          {
               spGetProcesoComparacion validar = new(_dbConnectContext)
               {
                    Factura = factura,
                    Orden = orden
               };
               var response = await validar.GetList<Producto>();
               if (response == null)
               {
                    return new List<Producto>();
               }
               return response;
          }


          /// <summary>
          /// Gets the details orders.
          /// </summary>
          /// <param name="noOrder">The no order.</param>
          /// <returns></returns>
          public async Task<List<OrderReject>?> GetOrderDetails(string noOrder, string branch)
          {
               spGetOrderDetailsReject storedProcedure = new spGetOrderDetailsReject(_dbConnectContext)
               {
                    NoOrden = noOrder
               };
               return await storedProcedure.GetList<OrderReject>();
          }

          /// <summary>
          /// Saves the equate elements.
          /// </summary>
          /// <returns></returns>
          /// <exception cref="System.NotImplementedException"></exception>
          public async Task<InvoiceDataResponse> SaveEquateElements(InvoiceResponse dataInvoice, List<Producto> products)
          {
               spSetInvoiceData storedProcedure = new spSetInvoiceData(_dbConnectContext)
               {
                    UUID = dataInvoice.Comprobante.Complemento.TimbreFiscalDigital.UUID,
                    RutaXml = dataInvoice.PathXml,
                    RutaPdf = dataInvoice.PathPdf,
                    NoOrdenes = dataInvoice.ReceiptDetails.ConvertObjectToJson(),
                    JsonComparacion = products.ConvertObjectToJson(),
                    JsonComprobante = dataInvoice.Comprobante.ConvertObjectToJson(),
                    DocumentoIdSAP = "",
               };
               return await storedProcedure.GetData<InvoiceDataResponse>();

          }
          public async Task<GenericResponse> UpdateEquateElements(int facturaId, InvoiceDataResponse invoice, InvoiceResponse dataInvoice)
          {
               Parameter? parameter = await _dataSettingsServices.GetParameter("DocumentsPath");
               string path = parameter.Value;
               //Lectura de documentos
               var bufferXML = System.IO.File.ReadAllBytes(dataInvoice.PathXml);
               var bufferPdf = System.IO.File.ReadAllBytes(dataInvoice.PathPdf);
               //Eliminamos de la ruta temporal
               System.IO.File.Delete(dataInvoice.PathXml);
               System.IO.File.Delete(dataInvoice.PathPdf);
               //GUardamos en la ruta final
               var comprobante = bufferXML.ConvertXMLToObtect<Comprobante>();
               dataInvoice.PathXml = dataInvoice.PathXml.Replace("EnProceso", $"{comprobante.Fecha.Year}\\{comprobante.Fecha.Month}");
               dataInvoice.PathPdf = dataInvoice.PathPdf.Replace("EnProceso", $"{comprobante.Fecha.Year}\\{comprobante.Fecha.Month}");
               if (!System.IO.Directory.Exists($"{path}\\{comprobante.Receptor.Rfc}\\{comprobante.Fecha.Year}"))
                    System.IO.Directory.CreateDirectory($"{path}\\{comprobante.Receptor.Rfc}\\{comprobante.Fecha.Year}");
               if (!System.IO.Directory.Exists($"{path}\\{comprobante.Receptor.Rfc}\\{comprobante.Fecha.Year}\\{comprobante.Fecha.Month}"))
                    System.IO.Directory.CreateDirectory($"{path}\\{comprobante.Receptor.Rfc}\\{comprobante.Fecha.Year}\\{comprobante.Fecha.Month}");
               System.IO.File.WriteAllBytes(dataInvoice.PathPdf, bufferPdf);
               System.IO.File.WriteAllBytes(dataInvoice.PathXml, bufferXML);
               setSetUpdateInvoiceData sp = new setSetUpdateInvoiceData(_dbConnectContext)
               {
                    FacturaId = facturaId,
                    DocumentId = invoice.SupplierInvoice,
                    Year = invoice.Year,
                    RutaXml = dataInvoice.PathXml,
                    RutaPdf = dataInvoice.PathPdf,
               };
               return await sp.GetData<GenericResponse>();
          }
          /// <summary>
          /// Saves the order details.
          /// </summary>
          /// <param name="message">The message.</param>
          /// <param name="order">The order.</param>
          /// <param name="details">The details.</param>
          /// <returns></returns>
          public async Task<GenericResponse> SaveOrderDetails(string message, SAPOrder order, List<SAPOrderDetail> details)
          {
               try
               {
                    var parameter = await _dataSettingsServices.GetParameter("EmailReject");
                    if (parameter == null || String.IsNullOrEmpty(parameter.Value))
                    {
                         return new GenericResponse("No esta configurado el correo para envío del rechazo");
                    }
                    details = details.Where(x => x.Estado == "Activo").ToList();
                    foreach (var detail in details)
                    {
                         detail.Estado = "Rechazado";
                         detail.MotivoRechazo = message;
                         detail.CorreoEnvio = parameter.Value;
                    }
                    spSetOrderDetailsReject storedProcedure = new spSetOrderDetailsReject(_dbConnectContext)
                    {
                         NoOrden = order.NoOrden,
                         JsonOrden = order.ConvertObjectToJson(),
                         JsonDetalle = details.ConvertObjectToJson(),
                    };
                    var result = await storedProcedure.GetData<GenericResponse>();
                    if (result == null)
                         return new GenericResponse(storedProcedure.GetErrors());
                    return result;
               }
               catch (Exception ex)
               {
                    return new GenericResponse(ex.Message);
               }
          }
          /// <summary>
          /// Sends the reject.
          /// </summary>
          /// <param name="message">The message.</param>
          /// <param name="order">The order.</param>
          /// <param name="details">The details.</param>
          /// <returns></returns>
          public async Task<GenericResponse> SendReject(string message, SAPOrder order, List<SAPOrderDetail> details)
          {
               try
               {
                    details = await GetOrderDetailsRejectData(order, details);
                    if (!details.Any())
                    {
                         return new GenericResponse("El detalle de la orden ya fue enviado");
                    }
                    string? sendemail = await GetEmailPurchasingGroup(details);
                    var parameter = await _dataSettingsServices.GetParameter("EmailReject");
                    if (string.IsNullOrEmpty(sendemail) && (parameter == null || String.IsNullOrEmpty(parameter.Value)))
                    {
                         return new GenericResponse("No esta configurado el correo para envío del rechazo");
                    }
                    var user = await _AccountServices.GetUser();
                    if (user?.RolId == (int)RolType.Proveedor)
                    {
                         order.ProveedorId = user?.Usuario;
                         order.ProveedorRFC = user?.Rfc;
                         order.ProveedorRazonSocial = user?.Nombre;
                    }
                    var emailBody = await _templateRendererService.RenderViewToStringAsync(new RejectEmailTemplateModel
                    {
                         Motivo = message,
                         Date = DateTime.Now,
                         Order = order,
                         Details = details
                    });
                    var result = await _emailServices.SendMessageAsync(sendemail, parameter?.Value?.Split(';'), "Rechazo de Productos", emailBody);
                    if (!result)
                         return new GenericResponse("Error al intentar enviar el correo de rechazo");
                    return new GenericResponse();
               }
               catch (Exception ex)
               {
                    return new GenericResponse(ex.Message);
               }
          }
          private async Task<string?> GetEmailPurchasingGroup(List<SAPOrderDetail> details)
          {
               spGetEmailPurchasingGroup sp = new spGetEmailPurchasingGroup(_dbConnectContext);
               sp.Key = details.Select(x => x.GrupoCompras).First();
               return await sp.StoreProcedureExecuteScalar<string>();
          }
          private async Task<List<SAPOrderDetail>> GetOrderDetailsRejectData(SAPOrder order, List<SAPOrderDetail> details)
          {
               var rejectData = await GetOrderDetails(order.NoOrden, order.Sucursal);
               foreach (var item in details)
               {
                    item.Estado = rejectData.Where(x => x.IdDocumento == item.DocumentoId).Select(y => y.MotivoRechazo).FirstOrDefault() == null ? "Activo" : "Rechazado";
               }
               var filter = details.Where(x => x.Estado == "Rechazado").Select(y => y.DocumentoId).ToList();
               return details.Where(x => !filter.Contains(x.DocumentoId)).ToList();
          }

          /// <summary>
          /// Obtiene las recepciones ya facturadas para una lista de órdenes de compra.
          /// Extrae las claves únicas (NumeroEntrada, EjercicioFiscal, NoPartida) del JSON guardado en gts_pp_Facturas.
          /// Implementa degradación graceful: si falla, retorna lista vacía sin romper el flujo.
          /// </summary>
          /// <param name="orderNumbers">Lista de números de orden de compra</param>
          /// <returns>Lista de claves de recepciones ya facturadas</returns>
          public async Task<List<InvoicedReceiptKey>> GetInvoicedReceiptsByOrders(List<string> orderNumbers)
          {
               try
               {
                    if (orderNumbers == null || !orderNumbers.Any())
                         return new List<InvoicedReceiptKey>();

                    var invoicedReceipts = new List<InvoicedReceiptKey>();

                    foreach (var orderNumber in orderNumbers.Distinct())
                    {
                         try
                         {
                              spGetInvoicedReceipts sp = new spGetInvoicedReceipts(_dbConnectContext)
                              {
                                   NoOrden = orderNumber
                              };

                              var result = await sp.GetList<InvoicedReceiptData>();

                              if (result?.Any() == true)
                              {
                                   invoicedReceipts.AddRange(
                                        result
                                             .Where(item =>
                                                  !string.IsNullOrEmpty(item.NumeroEntrada) &&
                                                  !string.IsNullOrEmpty(item.EjercicioFiscal) &&
                                                  !string.IsNullOrEmpty(item.NoPartida))
                                             .Select(item => new InvoicedReceiptKey
                                             {
                                                  NumeroEntrada = item.NumeroEntrada,
                                                  EjercicioFiscal = item.EjercicioFiscal,
                                                  NoPartida = item.NoPartida,
                                                  FacturaId = item.FacturaId,
                                                  UUID = item.UUID
                                             })
                                   );
                              }
                         }
                         catch (Exception exInner)
                         {
                              System.Diagnostics.Debug.WriteLine($"[OrderServices] Error en orden {orderNumber}: {exInner.Message}");
                         }
                    }

                    System.Diagnostics.Debug.WriteLine($"[OrderServices] Recepciones ya facturadas encontradas: {invoicedReceipts.Count}");
                    return invoicedReceipts;
               }
               catch (Exception ex)
               {
                    System.Diagnostics.Debug.WriteLine($"[OrderServices] Error general en GetInvoicedReceiptsByOrders: {ex.Message}");
                    return new List<InvoicedReceiptKey>(); // Graceful degradation
               }
          }

          #region Helpers
          private string GetDetailData(List<SAPOrderDetail> details)
          {
               StringBuilder data = new StringBuilder();
               foreach (SAPOrderDetail detail in details.Where(x => x.Estado == ""))
               {
                    data.AppendFormat("<tr>");
                    data.AppendFormat("<td>{0}</td>", detail.SKU);
                    data.AppendFormat("<td>{0}</td>", detail.Descripcion);
                    data.AppendFormat("<td>{0}</td>", detail.Cantidad);
                    data.AppendFormat("<td>{0}</td>", String.Format("{0:C}", detail.PrecioUnitario));
                    data.AppendFormat("</tr>");
                    data.AppendLine();
               }
               return data.ToString();
          }
          #endregion
     }
}

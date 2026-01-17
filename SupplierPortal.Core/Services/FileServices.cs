using Microsoft.AspNetCore.Components.Forms;
using SupplierPortal.Abstractions.Helpers;
using SupplierPortal.Abstractions.Models.CFDI;
using SupplierPortal.HttpPac.Interfaces;

namespace SupplierPortal.Core.Services
{
     /// <summary>
     /// Implementación del servicio para manejo de archivos
     /// </summary>
     /// <seealso cref="SupplierPortal.Core.Interfaces.IFileServices" />
     public class FileServices : IFileServices
     {
          private IDataSettingsServices _settings;
          private readonly IDbConnectContext _dbConnectContext;
          private readonly IPacServices _pacServices;
          private readonly IAccountService _accountServices;
          private readonly ISapService _sapServices;
          readonly IMIROServices _mIROServices;
          /// <summary>
          /// Inicializa una nueva instancia de <see cref="FileServices"/>
          /// </summary>
          /// <param name="blobStorage">The BLOB storage.</param>
          public FileServices(IDataSettingsServices settings, IDbConnectContext dbConnectContext, IPacServices pacServices, IAccountService accountServices, ISapService sapServices
                , IMIROServices mIROServices)
          {
               _settings = settings;
               _dbConnectContext = dbConnectContext;
               _pacServices = pacServices;
               _sapServices = sapServices;
               _accountServices = accountServices;
               _mIROServices = mIROServices;
          }
          /// <summary>
          /// Exports the excel.
          /// </summary>
          /// <typeparam name="T"></typeparam>
          /// <param name="request">The request.</param>
          /// <returns></returns>
          public async Task<byte[]> ExportExcel<T>(DataRequest<T> request, List<TableColumn> columnNames)
          {
               return ExtensionExcel.GenerateExcel(request.FileName, request.Data, columnNames);
          }
          /// <summary>
          /// Exports the PDF.
          /// </summary>
          /// <typeparam name="T"></typeparam>
          /// <param name="request">The request.</param>
          /// <returns></returns>
          public async Task<byte[]> ExportPdf<T>(DataRequest<T> request, List<TableColumn> columnNames)
          {
               Console.WriteLine($"[FileServices] ExportPdf - FileName: {request.FileName}, Data count: {request.Data?.Count ?? 0}, Columns: {columnNames?.Count ?? 0}");
               var result = ExtensionExcel.GeneratePdf(request.FileName, request.Data, columnNames);
               Console.WriteLine($"[FileServices] ExportPdf - Resultado: {result?.Length ?? 0} bytes");
               return result;
          }

          /// <summary>
          /// Exports the PDF with header information.
          /// </summary>
          /// <typeparam name="T"></typeparam>
          /// <param name="request">The request.</param>
          /// <param name="columnNames">The column names.</param>
          /// <param name="headerInfo">The header information.</param>
          /// <returns></returns>
          public async Task<byte[]> ExportPdf<T>(DataRequest<T> request, List<TableColumn> columnNames, object headerInfo)
          {
               var result = ExtensionExcel.GeneratePdf(request.FileName, request.Data, columnNames, headerInfo);
               return result;
          }

          /// <summary>
          /// Exports the Excel with header information.
          /// </summary>
          /// <typeparam name="T"></typeparam>
          /// <param name="request">The request.</param>
          /// <param name="columnNames">The column names.</param>
          /// <param name="headerInfo">The header information.</param>
          /// <returns></returns>
          public async Task<byte[]> ExportExcel<T>(DataRequest<T> request, List<TableColumn> columnNames, object headerInfo)
          {
               return ExtensionExcel.GenerateExcel(request.FileName, request.Data, columnNames, headerInfo);
          }
          /// <summary>
          /// Saves the documents.
          /// </summary>
          /// <param name="browserFileXml">The browser file XML.</param>
          /// <param name="browserFilepdf">The browser filepdf.</param>
          /// <returns></returns>
          public async Task<InvoiceResponse> SaveDocuments(IBrowserFile browserFileXml, IBrowserFile browserFilepdf)
          {
               User? user = null;
               byte[] bufferXML;
               string documentXML = String.Empty;
               try
               {
                    user = await _accountServices.GetUser();
                    //TODO: corregir lectura de documentos
                    if (browserFilepdf == null || browserFilepdf.Size == 0)
                         return new InvoiceResponse("Es obligatorio adjuntar archivo PDF");
                    if (browserFileXml == null || browserFileXml.Size == 0)
                         return new InvoiceResponse("Es obligatorio adjuntar archivo XML");
                    Parameter? parameter = await _settings.GetParameter("DocumentsPath");
                    if (parameter == null || String.IsNullOrEmpty(parameter.Value))
                         return new InvoiceResponse("No existe la configuracion de destino para los documentos. Contactar a soporte. ");
                    string path = parameter.Value;
                    byte[] bufferPdf;
                    using (var memoryStream = new MemoryStream())
                    {
                         await browserFileXml.OpenReadStream(browserFileXml.Size).CopyToAsync(memoryStream);
                         bufferXML = memoryStream.ToArray();
                    }
                    using (var memoryStream = new MemoryStream())
                    {
                         await browserFilepdf.OpenReadStream(browserFilepdf.Size).CopyToAsync(memoryStream);
                         bufferPdf = memoryStream.ToArray();
                    }
                    documentXML = bufferXML.GetString();
                    var comprobante = bufferXML.ConvertXMLToObtect<Comprobante>();
                    if (comprobante == null)
                    {
                         return new InvoiceResponse("Error al leer el archivo del comprobante fiscal digital");
                    }
                    if (!System.IO.Directory.Exists(path))
                         System.IO.Directory.CreateDirectory(path);
                    if (!System.IO.Directory.Exists($"{path}\\{comprobante.Receptor.Rfc}"))
                         System.IO.Directory.CreateDirectory($"{path}\\{comprobante.Receptor.Rfc}");
                    if (!System.IO.Directory.Exists($"{path}\\{comprobante.Receptor.Rfc}\\EnProceso"))
                         System.IO.Directory.CreateDirectory($"{path}\\{comprobante.Receptor.Rfc}\\EnProceso");

                    string fileName = $"{comprobante.Receptor.Rfc}_{comprobante.Serie}_{comprobante.Folio}".CleanFileName();
                    var response = new InvoiceResponse()
                    {
                         PathXml = $"{path}\\{comprobante.Receptor.Rfc}\\EnProceso\\{fileName}.xml",
                         PathPdf = $"{path}\\{comprobante.Receptor.Rfc}\\EnProceso\\{fileName}.pdf",
                         Comprobante = comprobante,
                    };
                    System.IO.File.WriteAllBytes(response.PathPdf, bufferPdf);
                    System.IO.File.WriteAllBytes(response.PathXml, bufferXML);

                    await _settings.WriteLogInvoice(user.Usuario, "Proceso de comparación", documentXML, true);
                    return response;
               }
               catch (Exception ex)
               {
                    await _settings.WriteLogInvoice(user.Usuario, ex.Message, documentXML, false);
                    return new InvoiceResponse(ex.Message);
               }
          }
          /// <summary>
          /// Validates the XML payment document.
          /// </summary>
          /// <param name="fileXml">The file XML.</param>
          /// <returns></returns>
          public async Task<InvoiceResponse> ValidateXmlPaymentDocument(IBrowserFile fileXml)
          {
               string documentXML = String.Empty;
               User? user = null;
               try
               {
                    user = await _accountServices.GetUser();
                    var invoiceResponse = await ValidateXMLBase(fileXml);
                    documentXML = invoiceResponse.DocumentXML;
                    if (!invoiceResponse.Invoice.Result)
                    {
                         await _settings.WriteLogInvoice(user.Usuario, $"{invoiceResponse.Invoice.Message}", documentXML, false);
                         return new InvoiceResponse(invoiceResponse.Invoice.Message);
                    }
                    if (invoiceResponse.Invoice.Comprobante.TipoDeComprobante != "P")
                    {
                         await _settings.WriteLogInvoice(user.Usuario, $"El comprobante fiscal digital debe ser tipo pago", documentXML, false);
                         return new InvoiceResponse("El comprobante fiscal digital debe ser tipo pago");
                    }
                    if (invoiceResponse.Invoice.Comprobante.Complemento.Pagos == null)
                    {
                         await _settings.WriteLogInvoice(user.Usuario, $"El comprobante fiscal digital no cuenta con el complemento de pagos", documentXML, false);
                         return new InvoiceResponse("El comprobante fiscal digital no cuenta con el complemento de pagos");
                    }
                var response = await ValidatePac(invoiceResponse.Invoice.Comprobante);
                if (!response.Result)
                {
                    await _settings.WriteLogInvoice(user.Usuario, $"{response.Message}", documentXML, false);
                    return new InvoiceResponse(response.Message);
                }
                return invoiceResponse.Invoice;
               }
               catch (Exception ex)
               {
                    await _settings.WriteLogInvoice(user.Usuario, ex.Message, documentXML, false);
                    return new InvoiceResponse(ex.Message);
               }
          }
          private async Task<GenericResponse> ValidatePac(Comprobante comprobante)
          {
               var pacSettings = await _settings.GetPACSettings();
               if (pacSettings == null)
               {
                    return new GenericResponse($"Error al recuperar las configuraciones del PAC");
               }

               // Convertir el total del comprobante a string para enviarlo al PAC
               string totalComprobante = comprobante.Total.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

               SupplierPortal.HttpPac.Models.VerificaCFDIResponse? resultPac;
               if (!pacSettings.IsProduction)
                    resultPac = await _pacServices.VerificaCFDIDemo(comprobante.Complemento.TimbreFiscalDigital.UUID, comprobante.Emisor.Rfc, comprobante.Receptor.Rfc, totalComprobante);
               else
                    resultPac = await _pacServices.VerificaCFDI(comprobante.Complemento.TimbreFiscalDigital.UUID, comprobante.Emisor.Rfc, comprobante.Receptor.Rfc, totalComprobante);
               if (resultPac == null)
                    return new GenericResponse($"Ocurrio un problema al consultar al PAC");
               if (!resultPac.Result)
                    return new GenericResponse($"Error al validar comprobante: {resultPac.Error}");
               if (resultPac.Comprobante?.Estado != "Vigente")
                    return new GenericResponse($"Error al validar comprobante: {resultPac.Comprobante?.Estado}");
               return new GenericResponse() { Result = true };
          }
          private async Task<(InvoiceResponse Invoice, string DocumentXML)> ValidateXMLBase(IBrowserFile xml)
          {
               byte[] bufferXML;
               using (var memoryStream = new MemoryStream())
               {
                    await xml.OpenReadStream(xml.Size).CopyToAsync(memoryStream);
                    bufferXML = memoryStream.ToArray();
               }
               string documentXML = bufferXML.GetString();
               Comprobante comprobante = bufferXML.ConvertXMLToObtect<Comprobante>();
               if (!bufferXML.IsXmlFile())
                    return (new InvoiceResponse("Error al leer el archivo. No es un archivo XML."), documentXML);
               if (comprobante == null)
                    return (new InvoiceResponse("No es un archivo de un comprobante fiscal digital con versión 4.0"), documentXML);
               if (DateTime.Now.Year != comprobante.Fecha.Year)
                    return (new InvoiceResponse($"El comprobante fiscal digital tiene fecha de emisión {comprobante.Fecha.Year}. No es posible subir el XML en este ejercicio {DateTime.Now.Year}"), documentXML);
               if (comprobante.Emisor == null || string.IsNullOrEmpty(comprobante.Emisor.Rfc))
                    return (new InvoiceResponse("El comprobante fiscal digital no cuenta con rfc emisor"), documentXML);
               if (comprobante.Receptor == null || string.IsNullOrEmpty(comprobante.Receptor.Rfc))
                    return (new InvoiceResponse("El comprobante fiscal digital no cuenta con rfc receptor"), documentXML);
               var user = await _accountServices.GetUser();
               if (comprobante.Emisor.Rfc != user?.Rfc)
                    return (new InvoiceResponse("El RFC del emisor debe ser del proveedor en sesión"), documentXML);
               var catalogos = await _settings.GetCombo("RfcEmpresa");
               if (catalogos == null || catalogos.Count == 0)
                    return (new InvoiceResponse("No existe información en el catálogo de la razón social de la empresa "), documentXML);
               if (!catalogos.Any(x => x.Value == comprobante.Receptor.Rfc))
                    return (new InvoiceResponse("El RFC del receptor debe corresponder a la razón social de la empresa de la ordenes seleccionadas"), documentXML);
               if (comprobante.Complemento == null)
                    return (new InvoiceResponse("El comprobante fiscal digital no tiene el complemento definidos"), documentXML);
               if (comprobante.Complemento.TimbreFiscalDigital == null)
                    return (new InvoiceResponse("El comprobante fiscal digital no cuenta con un timbre fiscal digital"), documentXML);
               if (comprobante.Conceptos == null || comprobante.Conceptos.Count == 0)
                    return (new InvoiceResponse("El comprobante fiscal digital no cuenta con conceptos"), documentXML);
               return (new InvoiceResponse() { Result = true, Comprobante = comprobante }, documentXML);
          }
          /// <summary>
          /// Validates the XML document.
          /// </summary>
          /// <param name="fileXml">The file XML.</param>
          /// <returns></returns>
          public async Task<InvoiceResponse> ValidateXmlDocument(IBrowserFile fileXml, List<SAPOrder> orders)
          {
               User? user = null;
               byte[] bufferXML;
               string documentXML = String.Empty;
               bool esNotaCredito;
               try
               {
                    user = await _accountServices.GetUser();
                    var invoiceResponse = await ValidateXMLBase(fileXml);
                    documentXML = invoiceResponse.DocumentXML;
                    if (!invoiceResponse.Invoice.Result)
                    {
                         await _settings.WriteLogInvoice(user.Usuario, invoiceResponse.Invoice.Message, documentXML, false);
                         return new InvoiceResponse(invoiceResponse.Invoice.Message);
                    }
                    if (orders[0].TipoOrden == "NB" && invoiceResponse.Invoice.Comprobante.TipoDeComprobante != "I")
                    {
                         await _settings.WriteLogInvoice(user.Usuario, "El tipo de orden es Compra y el comprobante fiscal digital debe ser tipo ingreso", documentXML, false);
                         return new InvoiceResponse("El tipo de orden es Compra y el comprobante fiscal digital debe ser tipo ingreso");
                    }
                    if (orders[0].TipoOrden == "NB2" && invoiceResponse.Invoice.Comprobante.TipoDeComprobante != "E")
                    {
                         await _settings.WriteLogInvoice(user.Usuario, "El tipo de orden es Devolución y el comprobante fiscal digital debe ser tipo egreso", documentXML, false);
                         return new InvoiceResponse("El tipo de orden es Devolución y el comprobante fiscal digital debe ser tipo egreso");
                    }
                    esNotaCredito = orders[0].TipoOrden == "NB2" && invoiceResponse.Invoice.Comprobante.TipoDeComprobante == "E";
                    if (invoiceResponse.Invoice.Comprobante.Conceptos.Where(x => string.IsNullOrEmpty(x.NoIdentificacion)).Any())
                    {
                         await _settings.WriteLogInvoice(user.Usuario, "El comprobante fiscal digital no cuenta con conceptos", documentXML, false);
                         return new InvoiceResponse("El comprobante no tiene todos conceptos mapeados en NoIdentificacion que es necesario para la comparación");
                    }
                    var invoiceTaxDetails = await ValidateTax(invoiceResponse.Invoice.Comprobante);
                    if (!invoiceTaxDetails.Result)
                    {
                         await _settings.WriteLogInvoice(user.Usuario, invoiceTaxDetails.Message, documentXML, false);
                         return new InvoiceResponse(invoiceTaxDetails.Message);
                    }

                    var invoice = await _mIROServices.GetInvoice(invoiceResponse.Invoice.Comprobante.Complemento.TimbreFiscalDigital.UUID);
                    if (invoice.Result && invoice.Data != null && invoice.Data.Result != null && invoice.Data.Result.Count > 0)
                    {
                         string duplicateMsg = $"El comprobante fiscal digital {invoiceResponse.Invoice.Comprobante.Complemento.TimbreFiscalDigital.UUID} ya se encuentra registrado con la factura {invoice.Data.Result[0].SupplierInvoice} del ejercicio {invoice.Data.Result[0].FiscalYear}. (Referencia: {invoice.Data.Result[0].AssignmentReference})";
                         await _settings.WriteLogInvoice(user.Usuario, duplicateMsg, documentXML, false);
                         return new InvoiceResponse() { Result = false, Message = duplicateMsg };
                    }
                    if(esNotaCredito)
                    {
                         if (invoiceResponse.Invoice.Comprobante.CfdiRelacionados == null || !invoiceResponse.Invoice.Comprobante.CfdiRelacionados.CfdiRelacionado.Any())
                              return new InvoiceResponse() { Result = false, Message = "El XML de la nota de crédito no cuenta con la información de 'CFDI Relacionados', la cual es obligatoria." };
                         
                         var uuidRelacionado = invoiceResponse.Invoice.Comprobante.CfdiRelacionados.CfdiRelacionado[0].UUID;
                         var devolucion = await _mIROServices.GetInvoice(uuidRelacionado);
                         
                         if (!devolucion.Result || devolucion.Data == null || devolucion.Data.Result == null || devolucion.Data.Result.Count == 0)
                         {
                              string notFoundMsg = $"El comprobante fiscal digital relacionado {uuidRelacionado} no se encuentra registrado en el sistema. Es necesario que la factura original esté procesada antes de registrar una nota de crédito.";
                              await _settings.WriteLogInvoice(user.Usuario, notFoundMsg, documentXML, false);
                              return new InvoiceResponse() { Result = false, Message = notFoundMsg };
                         }
                    }

                    var responseDetails = await _sapServices.GetOrderDetailsComparisonData(orders, orders[0].TipoOrden);
                    if (responseDetails == null)
                    {
                         await _settings.WriteLogInvoice(user.Usuario, "La orden de compra no contiene elementos", documentXML, false);
                         return new InvoiceResponse($"La orden de compra no contiene elementos");

                    }
                    if (responseDetails.Where(x => string.IsNullOrEmpty(x.CodigoImpuesto)).Any())
                    {
                         await _settings.WriteLogInvoice(user.Usuario, "La orden(es) de compra no tienen todos los impuestos mapeados en TaxCode que es necesario para la comparación", documentXML, false);
                         return new InvoiceResponse("La orden(es) de compra no tienen todos los impuestos mapeados en TaxCode que es necesario para la comparación");
                    }
                    if (responseDetails.Where(x => string.IsNullOrEmpty(x.SKU)).Any())
                    {
                         await _settings.WriteLogInvoice(user.Usuario, "La orden(es) de compra no tienen todos los conceptos mapeados en ManufacturerPartNmbr que es necesario para la comparación", documentXML, false);
                         return new InvoiceResponse("La orden(es) de compra no tienen todos los conceptos mapeados en ManufacturerPartNmbr que es necesario para la comparación");
                    }
                    //agrupamos los numeros de indentifiacion iguales
                    if (responseDetails.Count() < invoiceResponse.Invoice.Comprobante.Conceptos.Select(c => new { c.NoIdentificacion }).Distinct().Count())
                    {
                         await _settings.WriteLogInvoice(user.Usuario, $"Los elementos ({responseDetails.Count()}) en la recepción  siempre debe ser mayor o igual al número de conceptos ({invoiceResponse.Invoice.Comprobante.Conceptos.Count}) del XML", documentXML, false);
                         return new InvoiceResponse($"Los elementos ({responseDetails.Count()}) en la recepción  siempre debe ser mayor o igual al número de conceptos ({invoiceResponse.Invoice.Comprobante.Conceptos.Count}) del XML");
                    }

                    spValidateUUID sp = new spValidateUUID(_dbConnectContext)
                    {
                         UUID = invoiceResponse.Invoice.Comprobante.Complemento.TimbreFiscalDigital.UUID
                    };
                    var result = await sp.GetData<GenericResponse>();
                    if (result == null)
                    {
                         await _settings.WriteLogInvoice(user.Usuario, $"Error al validar el comprobante físcal digital {sp.GetErrors()}", documentXML, false);
                         return new InvoiceResponse($"Error al validar el comprobante físcal digital {sp.GetErrors()}");
                    }
                    if (!result.Result)
                    {
                         //•	Si la OC es Devolución, el valor de UUID relacionado ya debe de existir en base de datos
                         await _settings.WriteLogInvoice(user.Usuario, $"{result.Message}", documentXML, false);
                         return new InvoiceResponse($"{result.Message}");
                    }
                var response = await ValidatePac(invoiceResponse.Invoice.Comprobante);
                if (!response.Result)
                {
                    await _settings.WriteLogInvoice(user.Usuario, "", documentXML, false);
                    return new InvoiceResponse(response.Message);
                }
                invoiceResponse.Invoice.ReceiptDetails = responseDetails;
                    invoiceResponse.Invoice.EsNotaCredito = esNotaCredito;
                    invoiceResponse.Invoice.TaxDetails = invoiceTaxDetails;
                    return invoiceResponse.Invoice;
               }
               catch (Exception ex)
               {
                    await _settings.WriteLogInvoice(user.Usuario, ex.Message, documentXML, false);
                    return new InvoiceResponse(ex.Message);
               }
          }

          private async Task<InvoiceTaxDetails> ValidateTax(Comprobante comprobante)
          {
               if (comprobante.Impuestos == null || comprobante.Impuestos.Retenciones == null || comprobante.Impuestos.Retenciones.Count == 0)
                    return new InvoiceTaxDetails() { Result = true, Message = "" };

               spGetValidateTax sp = new spGetValidateTax(_dbConnectContext)
               {
                    Regimen = comprobante.Emisor.RegimenFiscal,
                    Conceptos = comprobante.Conceptos.ConvertObjectToJson()
               };
               var response = sp.Execute<InvoiceTaxDetails>();
               if (sp.ExistErrors())
                    return new InvoiceTaxDetails() { Result = false, Message = sp.GetErrors() };
               return response;
          }
     }
}

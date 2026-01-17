using Microsoft.AspNetCore.Components.Forms;
using SupplierPortal.Abstractions.Helpers;
using SupplierPortal.Abstractions.Models;
using SupplierPortal.Abstractions.Models.CFDI;

namespace SupplierPortal.Core.Services
{
    public class PaymentsService: IPaymentsService
    {
        private readonly IDbConnectContext _dbConnectContext;
        private readonly IDataSettingsServices _settings;
        private readonly IAccountService _accountServices;
        private readonly ISapService _sapServices;
        public PaymentsService(IAccountService accountServices, IDataSettingsServices settings, IDbConnectContext dbConnectContext, ISapService sapServices)
        {
            _settings = settings;
            _dbConnectContext = dbConnectContext;
            _accountServices = accountServices;
            _sapServices = sapServices;
        }

        public async Task<GenericResponse> SavePaymentsElements(InvoiceResponse dataInvoice,List<PaymentValidate> validateData, PaymentComplementModel paymentComplementModel)
        {
            try
            {
                var response = await SavePaymentsDocuments(paymentComplementModel.Xml, paymentComplementModel.Pdf);
                PaymentH payemnt = GetHeaderPayment(dataInvoice);
                payemnt.RutalXml = response.PathXml;
                payemnt.RutaPdf = response.PathPdf;                
                List<PaymentD> payments = GetDetailtsPayment(dataInvoice);

                payments = payments.Select(payment =>
                {
                    payment.DocumentoId = validateData.FirstOrDefault(x => x.UUID == payment.UUID)?.NumeroDocumento;
                    return payment;
                }).ToList();

                spSetPaymentData sp = new spSetPaymentData(_dbConnectContext)
                {
                    Payment = payemnt.ConvertObjectToJson(),
                    Details = payments.ConvertObjectToJson()
                };
                var responseData =    sp.Execute<GenericResponse>();
                return responseData;
            }
            catch (Exception ex)
            {
                return new GenericResponse(ex.Message);
            }
        }
        public async Task<InvoiceResponse> SavePaymentsDocuments(IBrowserFile browserFileXml, IBrowserFile browserFilepdf)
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
                if (!System.IO.Directory.Exists($"{path}\\{comprobante.Receptor.Rfc}\\{comprobante.Fecha.Year}\\{comprobante.Fecha.Month}"))
                    System.IO.Directory.CreateDirectory($"{path}\\{comprobante.Receptor.Rfc}\\{comprobante.Fecha.Year}\\{comprobante.Fecha.Month}");

                string fileName = $"C_{comprobante.Receptor.Rfc}_{comprobante.Serie}_{comprobante.Folio}".CleanFileName();
                var response = new InvoiceResponse()
                {
                    PathXml = $"{path}\\{comprobante.Receptor.Rfc}\\{comprobante.Fecha.Year}\\{comprobante.Fecha.Month}\\{fileName}.xml",
                    PathPdf = $"{path}\\{comprobante.Receptor.Rfc}\\{comprobante.Fecha.Year}\\{comprobante.Fecha.Month}\\{fileName}.pdf",
                    Comprobante = comprobante,
                };
                System.IO.File.WriteAllBytes(response.PathPdf, bufferPdf);
                System.IO.File.WriteAllBytes(response.PathXml, bufferXML);               
                return response;
            }
            catch (Exception ex)
            {
                await _settings.WriteLogInvoice(user.Usuario, ex.Message, documentXML, false);
                return new InvoiceResponse(ex.Message);
            }
        }
          public async Task<List<PaymentValidate>> ValidatePaymentsElements(InvoiceResponse dataInvoice, IBrowserFile fileXml)
          {
               var user = await _accountServices.GetUser();
               try
               {

                    byte[] bufferXML;
                    using (var memoryStream = new MemoryStream())
                    {
                         await fileXml.OpenReadStream(fileXml.Size).CopyToAsync(memoryStream);
                         bufferXML = memoryStream.ToArray();
                    }
                    string documentXML = bufferXML.GetString();
                    PaymentH payemnt = GetHeaderPayment(dataInvoice);
                    List<PaymentD> payments = GetDetailtsPayment(dataInvoice);
                    spValidatePaymentsComplement sp = new spValidatePaymentsComplement(_dbConnectContext)
                    {
                         Payment = payemnt.ConvertObjectToJson(),
                         Details = payments.ConvertObjectToJson()
                    };
                    //Validamos internamente
                    var result = await sp.GetList<PaymentValidate>();
                    if (result == null)
                    {
                         await _settings.WriteLogInvoice(user.Usuario, $"Error al validar el comprobante físcal digital {sp.GetErrors()}", documentXML, false);
                         return new List<PaymentValidate>();
                    }
                    //solo buscamos aquellos que no hayan sido mapeados
                    foreach (var item in result.Where(x => !string.IsNullOrEmpty(x.DocumentoIdSAP) && string.IsNullOrEmpty(x.NumeroDocumento) && x.Estado))
                    {
                         try
                         {
                              //recuperamos los pagos relacionados al documento 
                              var apipayments = await _sapServices.GetPaymentInvoices(item.DocumentoIdSAP);
                              if (apipayments == null)
                              {
                                   item.Estado = false;
                                   item.Mensaje = "No tiene complemento de pago";
                                   continue;
                              }
                              item.NumeroDocumento = apipayments.NumeroDocumento;
                         }                        
                         catch (Exception ex)
                         {
                              item.Estado = false;
                              item.Mensaje = ex.Message;
                         }

                    }


                    return result;
               }
               catch (Exception ex)
               {
                    await _settings.WriteLogInvoice(user.Usuario, ex.Message, "", false);
                    return new List<PaymentValidate>();
               }
          }
        private List<PaymentD> GetDetailtsPayment(InvoiceResponse dataInvoice)
        {
            return dataInvoice.Comprobante.Complemento.Pagos.Pago
                    .SelectMany(pago => pago.DoctoRelacionado.Select(x => new PaymentD
                    {
                        UUID = x.IdDocumento,
                        Serie = x.Serie,
                        Folio = x.Folio,
                        DocumentoId = "",
                        ImportePagado = x.ImpPagado,
                        Moneda = pago.MonedaP,
                        NoParcialidad = x.NumParcialidad,
                        ImporteSaldoAnterior = x.ImpSaldoAnt,
                        ImporteSaldoInsoluto = x.ImpSaldoInsoluto,
                        FechaPago = pago.FechaPago,
                        FormaDePago = pago.FormaDePagoP
                    })).ToList();
        }
        private PaymentH GetHeaderPayment(InvoiceResponse dataInvoice)
        {
            return new PaymentH()
            {
                RutalXml = dataInvoice.PathXml,
                RutaPdf = dataInvoice.PathPdf,
                Serie = dataInvoice.Comprobante.Serie,
                Folio = dataInvoice.Comprobante.Folio,
                UUID = dataInvoice.Comprobante.Complemento.TimbreFiscalDigital.UUID,
                MontoTotal = dataInvoice.Comprobante.Complemento.Pagos.Totales.MontoTotalPagos,
                Fecha = dataInvoice.Comprobante.Fecha
            };
        }
    }
}

using Microsoft.Extensions.Configuration;
using SupplierPortal.Core.Abstractions;
using System.Text;

namespace SupplierPortal.HttpPac.Services
{
    /// <summary>
    /// Representa un servicio que puede enviar mensajes a la api del PAC
    /// </summary>
    /// <seealso cref="SupplierPortal.HttpPac.Interfaces.IHttpPACClientService" />
    public class HttpPACClientService : IHttpPACClientService
    {

        readonly IDataSettingsServices _dataSettingsServices;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="HttpPACClientService"/> 
        /// </summary>
        /// <param name="httpClient">cliente HTTP</param>
        /// <param name="dataSettingsServices">Configuración de la API del PAC</param>
        public HttpPACClientService(IDataSettingsServices dataSettingsServices, IConfiguration configuration)
        {
            _dataSettingsServices = dataSettingsServices;
            _configuration = configuration;
        }

        /// <summary>
        /// Recibe los parámetros para verificar si el comprobante fue Certificado por el SAT
        /// (vigente, cancelado o No encontrado). Devuelve un xml en formato String con el
        /// resultado de la verificación.
        /// </summary>
        /// <param name="uuid">uuid del comprobante</param>
        /// <param name="RFCEmisor">RFC emisor del comprobate</param>
        /// <param name="RFCReceptor">RFC receptor del comprobante</param>
        /// <param name="total">Total del comprobante</param>
        /// <returns></returns>
        public async Task<DataResult<T>> VerificaCFDI<T>(string uuid, string RFCEmisor, string RFCReceptor, string total)
        {
            try
            {
                PACSettings? settings = await _dataSettingsServices.GetPACSettings();
                if (settings == null)
                {
                    await _dataSettingsServices.WriteLog("", "No están configuradas las credenciales para el PAC");
                    return DataResult<T>.InternalServerError("Error interno");
                }

                var passphrase = _configuration["AppKey"];
                var password = EncryptorService.Decrypt(settings.Password, passphrase);

                string soapRequest = $@"<?xml version=""1.0"" encoding=""ISO-8859-1""?>
                                        <SOAP-ENV:Envelope
                                            xmlns:SOAP-ENV=""http://schemas.xmlsoap.org/soap/envelope/""
                                            xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
                                            xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
                                            xmlns:SOAP-ENC=""http://schemas.xmlsoap.org/soap/encoding/""
                                            SOAP-ENV:encodingStyle=""http://schemas.xmlsoap.org/soap/encoding/""
                                            xmlns:tns=""http://208.100.15.34/"">
                                            <SOAP-ENV:Body>
                                                <tns:verificaCFDIRequest>
                                                    <user xsi:type=""xsd:string"">{settings.User}</user>
                                                    <pswd xsi:type=""xsd:string"">{password.GetMd5Hash()}</pswd>
                                                    <uuid xsi:type=""xsd:string"">{uuid}</uuid>
                                                    <RFCEmisor xsi:type=""xsd:string"">{RFCEmisor}</RFCEmisor>
                                                    <RFCReceptor xsi:type=""xsd:string"">{RFCReceptor}</RFCReceptor>
                                                    <Total xsi:type=""xsd:string"">{total}</Total>
                                                </tns:verificaCFDIRequest>
                                            </SOAP-ENV:Body>
                                        </SOAP-ENV:Envelope>";

                return await ExecRequest<T>(settings.Url, $"{settings.Url}/verificaCFDI", new StringContent(soapRequest, Encoding.GetEncoding("ISO-8859-1"), "text/xml"));

            }
            catch (Exception ex)
            {
                await _dataSettingsServices.WriteLog("", ex);
                return DataResult<T>.InternalServerError("Error interno");
            }
        }
        /// <summary>
        /// Función activada por periodos indefinidos de tiempo, con la intención de realizar
        /// pruebas de consumo. El resultado de esta función es idéntica a la función "verificaCFDI",
        /// con la diferencia de la captura de pantalla tiene incluida la leyenda "demostración"
        /// y no consume créditos del corporativo
        /// </summary>
        /// <param name="uuid">uuid del comprobante</param>
        /// <param name="RFCEmisor">RFC emisor del comprobate</param>
        /// <param name="RFCReceptor">RFC receptor del comprobante</param>
        /// <param name="total">Total del comprobante</param>
        /// <returns></returns>
        public async Task<DataResult<T>> VerificaCFDIDemo<T>(string uuid, string RFCEmisor, string RFCReceptor, string total)
        {
            try
            {
                PACSettings? settings = await _dataSettingsServices.GetPACSettings();
                if (settings == null)
                {
                    await _dataSettingsServices.WriteLog("", "No estaán configuradas las credenciales para el PAC");
                    return DataResult<T>.InternalServerError("Error interno");
                }

                var passphrase = _configuration["AppKey"];
                var password = EncryptorService.Decrypt(settings.Password, passphrase);

                string soapRequest = $@"<?xml version=""1.0"" encoding=""ISO-8859-1""?>
                                        <SOAP-ENV:Envelope
                                            xmlns:SOAP-ENV=""http://schemas.xmlsoap.org/soap/envelope/""
                                            xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
                                            xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
                                            xmlns:SOAP-ENC=""http://schemas.xmlsoap.org/soap/encoding/""
                                            SOAP-ENV:encodingStyle=""http://schemas.xmlsoap.org/soap/encoding/""
                                            xmlns:tns=""http://208.100.15.34/"">
                                            <SOAP-ENV:Body>
                                                <tns:verificaCFDIDemoRequest>
                                                    <user xsi:type=""xsd:string"">{settings.User}</user>
                                                    <pswd xsi:type=""xsd:string"">{password.GetMd5Hash()}</pswd>
                                                    <uuid xsi:type=""xsd:string"">{uuid}</uuid>
                                                    <RFCEmisor xsi:type=""xsd:string"">{RFCEmisor}</RFCEmisor>
                                                    <RFCReceptor xsi:type=""xsd:string"">{RFCReceptor}</RFCReceptor>
                                                    <Total xsi:type=""xsd:string"">{total}</Total>
                                                </tns:verificaCFDIDemoRequest>
                                            </SOAP-ENV:Body>
                                        </SOAP-ENV:Envelope>";

                return await ExecRequest<T>(settings.Url, $"{settings.Url}/verificaCFDIDemo", new StringContent(soapRequest, Encoding.GetEncoding("ISO-8859-1"), "text/xml"));

            }
            catch (Exception ex)
            {
                await _dataSettingsServices.WriteLog("", ex);
                return DataResult<T>.InternalServerError("Error interno");
            }
        }


        private async Task<DataResult<T>> ExecRequest<T>(string soapServiceUrl, string SOAPAction, StringContent httpContent)
        {
            try
            {
                using HttpClient client = new HttpClient();
                // Crear la solicitud HttpContent con el XML de la solicitud SOAP
                httpContent.Headers.Add("SOAPAction", SOAPAction);
                // Enviar la solicitud HTTP POST
                HttpResponseMessage response = client.PostAsync(soapServiceUrl, httpContent).GetAwaiter().GetResult();
                string? result = response?.Content.ReadAsStringAsync().Result;
                // Asegurarse de que la respuesta fue exitosa            
                // Leer y devolver el contenido de la respuesta SOAP
                switch (response?.StatusCode)
                {
                    case HttpStatusCode.OK: //201
                    case HttpStatusCode.Created:
                    case HttpStatusCode.Accepted:
                        return DataResult<T>.Success(result);
                    case HttpStatusCode.Unauthorized: //401
                        return DataResult<T>.Unauthorized(result);
                    case HttpStatusCode.BadRequest: //400
                        return DataResult<T>.BadRequest(result);
                    case HttpStatusCode.InternalServerError: //500
                        return DataResult<T>.InternalServerError(result);
                    case HttpStatusCode.ServiceUnavailable: //500
                        return DataResult<T>.ServiceUnavailable(result);
                    default:
                        return DataResult<T>.Fail(response?.StatusCode.ToString(), result);
                }

            }
            catch (Exception ex)
            {
                await _dataSettingsServices.WriteLog("", ex);
                return DataResult<T>.InternalServerError("Error interno");
            }
        }

        #region Helpers                      

        #endregion

    }
}

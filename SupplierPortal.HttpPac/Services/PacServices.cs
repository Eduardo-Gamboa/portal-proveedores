using System;

namespace SupplierPortal.HttpPac.Services
{
    /// <summary>
    ///  Representa un servicio que puede enviar mensajes directos a la api del PAC
    /// </summary>
    /// <seealso cref="SupplierPortal.HttpPac.Interfaces.IPacServices" />
    public class PacServices : IPacServices
    {

        readonly IHttpPACClientService _Service;
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="PacServices"/> 
        /// </summary>
        /// <param name="httpSapService">The HTTP sap service.</param>
        public PacServices(IHttpPACClientService service)
        {
            this._Service = service;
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
        public async Task<VerificaCFDIResponse?> VerificaCFDI(string uuid, string RFCEmisor, string RFCReceptor, string total)
        {
            var result = await _Service.VerificaCFDI<SoapEnvelope>(uuid, RFCEmisor, RFCReceptor, total);
            if (!result.Status || result.Data == null || result.Data.Body == null || result.Data.Body.VerificaCFDIDemoResponse == null)
            {
                return new VerificaCFDIResponse() { Result = false, Error = result.Error };
            }
            var response = result.Data.Body.VerificaCFDIDemoResponse;
            if (String.IsNullOrEmpty(response.Return))
            {
                response.Result = false;
                response.Error = "No produjo resultado";
                return response;
            }
            if (response.Return.Contains("ERROR:"))
            {
                response.Result = false;
                response.Error = response.Return;
                return response;
            }
            response.Result = true;
            response.Error = "";
            response.Comprobante = response.Return.ConvertXMLToObtect<CFDIResult>();
            return response;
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
        public async Task<VerificaCFDIResponse?> VerificaCFDIDemo(string uuid, string RFCEmisor, string RFCReceptor, string total)
        {
            var result = await _Service.VerificaCFDIDemo<SoapEnvelope>(uuid, RFCEmisor, RFCReceptor, total);
            if (!result.Status || result.Data == null)
            {
                return new VerificaCFDIResponse() { Result = false, Error = result.Error };
            }
            var response = result.Data.Body.VerificaCFDIDemoResponse;
            if (String.IsNullOrEmpty(response.Return))
            {
                response.Result = false;
                response.Error = "No produjo resultado";
                return response;
            }
            if (response.Return.Contains("ERROR:"))
            {
                response.Result = false;
                response.Error = response.Return;
                return response;
            }
            response.Result = true;
            response.Error = "";
            response.Comprobante = response.Return.ConvertXMLToObtect<CFDIResult>();
            return response;
        }

    }
}

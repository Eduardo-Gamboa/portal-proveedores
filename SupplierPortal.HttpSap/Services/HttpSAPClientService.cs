using Microsoft.Extensions.Configuration;
using SupplierPortal.Core.Abstractions;

namespace SupplierPortal.HttpSap.Services
{
    /// <summary>
    ///  Representa un servicio que puede enviar mensajes a la api de SAP
    /// </summary>
    /// <seealso cref="SupplierPortal.HttpSap.Interfaces.IHttpSAPClientService" />
    public class HttpSAPClientService : IHttpSAPClientService
    {
        private HttpClient _httpClient;
        private Dictionary<string, string> _headers;
        readonly IDataSettingsServices _dataSettingsServices;
        private readonly IConfiguration _configuration;
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="HttpSAPClientService"/> 
        /// </summary>
        /// <param name="httpClient">The HTTP client.</param>
        /// <param name="dataSettingsServices">The data settings services.</param>
        public HttpSAPClientService(IDataSettingsServices dataSettingsServices, IConfiguration configuration)
        {
            _dataSettingsServices = dataSettingsServices;
            _headers = new Dictionary<string, string>();
            _configuration = configuration;
        }
        /// <summary>
        /// Servicio para obtener información
        /// </summary>
        /// <typeparam name="Response">tipo de respuesta.</typeparam>

        /// <param name="path">The path.</param>
        /// <returns></returns>
        public async Task<DataResult<Response>> Get<Response>(string serviceName, string path)
        {
            try
            {
                if (await SetAuthenticationHttpClient(serviceName))
                    return await ExecRequest<Response>($"{path}", HttpMethodTypes.GET);
                return DataResult<Response>.InternalServerError("Error interno");
            }
            catch (Exception ex)
            {
                await _dataSettingsServices.WriteLog("", ex);
                return DataResult<Response>.InternalServerError("Error interno");
            }
            

        }
        /// <summary>
        /// Servicio para enviar información
        /// </summary>
        /// <typeparam name="Response">tipo de respuesta.</typeparam>

        /// <param name="path">The path.</param>
        /// <returns></returns>
        public async Task<DataResult<Response>> Post<Response>(string serviceName, string path, string request)
        {
            try
            {
                if (await SetAuthenticationHttpClient(serviceName))
                    return await ExecRequest<Response>($"{path}", request, HttpMethodTypes.POST);
                return DataResult<Response>.InternalServerError("Error interno");
            }
            catch (Exception ex)
            {
                await _dataSettingsServices.WriteLog("", ex);
                return DataResult<Response>.InternalServerError("Error interno");
            }
            
        }
        #region Helpers      
        private async Task<bool> SetAuthenticationHttpClient(string serviceName)
        {
            var settings = await _dataSettingsServices.GetSAPSettings(serviceName);
            if(settings == null)
            {
                await _dataSettingsServices.WriteLog("", "No están configuradas las credenciales de sap");
                return false;
            }
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(settings.Url);
            _httpClient.DefaultRequestHeaders.Clear();
            var passphrase = _configuration["AppKey"];
            var password = EncryptorService.Decrypt(settings.Password, passphrase);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings.User}:{password}")));
            foreach (var header in _headers)
            {
                if (!_httpClient.DefaultRequestHeaders.Contains(header.Key))
                    _httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
            }
            return true;
        }
        private async Task<DataResult<TSuccess>> ExecRequest<TSuccess>(string uriPathMethod, FormUrlEncodedContent data, HttpMethodTypes httpMethod)
        {
            return await HandleResponseAsync<TSuccess>(uriPathMethod, data, httpMethod);
        }
        private async Task<DataResult<TSuccess>> ExecRequest<TSuccess>(string uriPathMethod, Dictionary<string, string> data, HttpMethodTypes httpMethod)
        {
            return await HandleResponseAsync<TSuccess>(uriPathMethod, new FormUrlEncodedContent(data), httpMethod);
        }
        private async Task<DataResult<TSuccess>> ExecRequest<TSuccess>(string uriPathMethod, MultipartFormDataContent data, HttpMethodTypes httpMethod)
        {
            return await HandleResponseAsync<TSuccess>(uriPathMethod, data, httpMethod);
        }
        private async Task<DataResult<TSuccess>> ExecRequest<TSuccess>(string uriPathMethod, string objRequest)
        {
            return await HandleResponseAsync<TSuccess>(uriPathMethod, objRequest != null ? new StringContent(objRequest, Encoding.UTF8, "application/json") : null, HttpMethodTypes.GET);
        }
        private async Task<DataResult<TSuccess>> ExecRequest<TSuccess>(string uriPathMethod)
        {
            return await HandleResponseAsync<TSuccess>(uriPathMethod, null, HttpMethodTypes.GET);
        }
        private async Task<DataResult<TSuccess>> ExecRequest<TSuccess>(string uriPathMethod, string objRequest, HttpMethodTypes httpMethod)
        {
            return await HandleResponseAsync<TSuccess>(uriPathMethod, objRequest != null ? new StringContent(objRequest, Encoding.UTF8, "application/json") : null, httpMethod);
        }
        private async Task<DataResult<TSuccess>> ExecRequest<TSuccess>(string uriPathMethod, HttpMethodTypes httpMethod)
        {
            return await HandleResponseAsync<TSuccess>(uriPathMethod, null, httpMethod);
        }
        /// <summary>
        /// Manejador asíncrono de peticiones a la api
        /// </summary>
        /// <typeparam name="TSuccess">Tipo de datos si es satisfactorio.</typeparam>
        /// <typeparam name="TError">Tipo de datos si es erroneo.</typeparam>
        /// <param name="uriPathMethod">Ruta de la petición</param>
        /// <param name="objRequest">Cuerpo de a peticion.</param>
        /// <param name="httpMethod">Tipo de evento de ejecucion (PUT,GET;POST;ETC).</param>
        /// <returns></returns>
        private async Task<DataResult<TSuccess>> HandleResponseAsync<TSuccess>(string uriPathMethod, HttpContent objRequest, HttpMethodTypes httpMethod)
        {
            string uri;
            try
            {
                if (String.IsNullOrEmpty(uriPathMethod))
                    uri = $"{_httpClient.BaseAddress}";
                else if (uriPathMethod.StartsWith("?"))
                    uri = $"{_httpClient.BaseAddress.ToString()}{uriPathMethod}";
                else
                    uri = $"{_httpClient.BaseAddress.ToString().PathURLFormat()}{uriPathMethod}";
                switch (httpMethod)
                {
                    case HttpMethodTypes.GET:
                    case HttpMethodTypes.POST:
                    case HttpMethodTypes.PUT:
                    case HttpMethodTypes.DELETE:
                        if (objRequest == null)
                        {
                            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                            break;
                        }
                        switch (objRequest)
                        {
                            case FormUrlEncodedContent:
                                _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                                break;
                            case MultipartFormDataContent:
                                _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("multipart/form-data"));
                                break;
                            case StringContent:
                                _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                                break;
                            default:
                                _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                                break;
                        }
                        break;
                }
                HttpResponseMessage? response = null;
                switch (httpMethod)
                {
                    case HttpMethodTypes.SEND:
                        using (var request = new HttpRequestMessage())
                        {
                            // Construccion de la peticion (Request)
                            if (objRequest != null)
                            {
                                var json = JsonConvert.SerializeObject(objRequest);
                                request.Content = new StringContent(json);
                                request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
                            }
                            request.Method = new HttpMethod(HttpMethodTypes.GET.ToString());
                            request.RequestUri = new Uri(uri, UriKind.RelativeOrAbsolute);
                            request.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));
                            response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
                        }
                        break;
                    case HttpMethodTypes.GET:
                        response = await _httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
                        break;
                    case HttpMethodTypes.POST:
                        response = await _httpClient.PostAsync(uri, objRequest);
                        break;
                    case HttpMethodTypes.PUT:
                        response = await _httpClient.PutAsync(uri, objRequest);
                        break;
                    case HttpMethodTypes.DELETE:
                        response = await _httpClient.DeleteAsync(uri);
                        break;
                }

                // auto logout on 401 response
                string? result = response?.Content.ReadAsStringAsync().Result;
                switch (response?.StatusCode)
                {
                    case HttpStatusCode.OK: //201
                    case HttpStatusCode.Created:
                    case HttpStatusCode.Accepted:
                        return DataResult<TSuccess>.Success(result);
                    case HttpStatusCode.Unauthorized: //401
                        return DataResult<TSuccess>.Unauthorized(result);
                    case HttpStatusCode.BadRequest: //400
                        return DataResult<TSuccess>.BadRequest(result);
                    case HttpStatusCode.InternalServerError: //500
                        return DataResult<TSuccess>.InternalServerError(result);
                    case HttpStatusCode.ServiceUnavailable: //500
                        return DataResult<TSuccess>.ServiceUnavailable(result);
                    default:
                        return DataResult<TSuccess>.Fail(response?.StatusCode.ToString(), result);
                }
            }
            catch (TaskCanceledException ex)
            {
                return DataResult<TSuccess>.ServiceUnavailable(ex.Message);
            }
            catch (Exception ex)
            {
                return DataResult<TSuccess>.ServiceUnavailable(ex.Message);
            }
            finally
            {
                if (_httpClient != null)
                    _httpClient.Dispose();
            }
        }
        public async Task ClearHeader(string name)
        {
            if (_headers.ContainsKey(name))
                _headers.Remove(name);
        }
        public async Task AddHeader(string name, string value)
        {
            if (_headers.ContainsKey(name))
                _headers[name] = value;
            else
                _headers.Add(name, value);
        }
        #endregion

    }
}


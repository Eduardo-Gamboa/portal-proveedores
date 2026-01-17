namespace SupplierPortal.HttpSap.Models
{
    /// <summary>
    /// Representa la respuesta del servicio httpCLient
    /// </summary>
    /// <typeparam name="TSuccess">Tipo de respuesta.</typeparam>    
    public class DataResult<TSuccess>
    {
        /// <summary>
        /// Otiene o establece un valor que indica el resultado <see cref="DataResult{TSuccess}"/>
        /// </summary>
        public bool Status { get; }
        /// <summary>
        /// Obtiene el estutus de la respuesta.
        /// </summary>
        public HttpStatusCode StatusCode { get; }
        /// <summary>
        /// Obtiene un mensaje de respuesta
        /// </summary>
        public string Message { get; }
        /// <summary>
        /// Obtiene el resultado original de la peticion
        /// </summary>
        public string? Result { get; }
        /// <summary>
        /// Obtiene o establece el resultado de salida de la peticiones
        /// </summary>
        public TSuccess Data { get; set; }
        /// <summary>
        /// Obtiene o establece el resultado solo si tiene errores
        /// </summary>
        public string Errors { get; set; }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DataResult{TSuccess}"/> 
        /// </summary>
        /// <param name="status">El valor de resultado de la petición</param>
        /// <param name="statusCode">El codio de estatus de la petición</param>
        /// <param name="message">Mensaje de salida de la petición</param>
        private DataResult(bool status, HttpStatusCode statusCode, string message) : this(status, statusCode, message, "")
        {

        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DataResult{TSuccess}"/> 
        /// </summary>
        /// <param name="status">El valor de resultado de la petición</param>
        /// <param name="statusCode">El codio de estatus de la petición</param>
        /// <param name="message">Mensaje de salida de la petición</param>
        /// <param name="result">El resultado o contestación de la petición .</param>
        private DataResult(bool status, HttpStatusCode statusCode, string message, string? result)
        {
            this.Status = status;
            this.StatusCode = statusCode;
            this.Message = message;
            this.Result = result;
            switch (statusCode)
            {
                case HttpStatusCode.OK: //201
                case HttpStatusCode.Created:
                case HttpStatusCode.Accepted:
                    this.Message = "";
                  Data = result.ConvertJsonToObject<TSuccess>();
                    break;
                case HttpStatusCode.Unauthorized: //401
                    Errors = result;
                    if (String.IsNullOrEmpty (result))
                        Errors = Message;                   
                    break;
                case HttpStatusCode.BadRequest: //400
                    Errors = result;
                    if (String.IsNullOrEmpty(result))
                        Errors = Message;
                    break;
                case HttpStatusCode.InternalServerError: //500
                    Errors = result;
                    if (String.IsNullOrEmpty(result))
                        Errors = Message;
                    break;
                case HttpStatusCode.ServiceUnavailable: //500
                    Errors = result;
                    if (String.IsNullOrEmpty(result))
                        Errors = Message;
                    break;
                default:
                    Errors = result;
                    if (String.IsNullOrEmpty(result))
                        Errors = Message;
                    break;
            }


        }
        /// <summary>
        /// La solicitud a sido exitosa
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<TSuccess> Success(string? result)
        {
            return new DataResult<TSuccess>(true, HttpStatusCode.OK, "200-La solicitud a sido exitosa", result);
        }
        /// <summary>
        /// La solicitud ha tenido éxito y se ha creado un nuevo recurso como resultado de ello
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<TSuccess> Created(string? result)
        {
            return new DataResult<TSuccess>(true, HttpStatusCode.Created, "201-La solicitud ha tenido éxito y se ha creado un nuevo recurso como resultado de ello", result);
        }
        /// <summary>
        /// Solicitud erronea,formato del objeto incorrecto. Contactar al administrador
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<TSuccess> BadRequest(string? result)
        {
            return new DataResult<TSuccess>(false, HttpStatusCode.BadRequest, "400-Solicitud erronea,formato del objeto incorrecto. Contactar al administrador ", result);
        }
        /// <summary>
        /// Usuario no autorizado,No se ha indicado o es incorrecto el Token JWT de acceso, es necesario volver a iniciar sesión
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<TSuccess> Unauthorized(string? result)
        {
            return new DataResult<TSuccess>(false, HttpStatusCode.Unauthorized, "401-Usuario no autorizado,No se ha indicado o es incorrecto el Token JWT de acceso, es necesario volver a iniciar sesión. Si persiste el problema contactar al administrador.", result);
        }
        /// <summary>
        ///Error interno del servidor. Contactar al administrador
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<TSuccess> InternalServerError(string? result)
        {
            return new DataResult<TSuccess>(false, HttpStatusCode.InternalServerError, "500-Error interno. Contactar al administrador", result);
        }
        /// <summary>
        /// Servidor no disponible. Contactar al administrador
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<TSuccess> ServiceUnavailable(string? result)
        {
            return new DataResult<TSuccess>(false, HttpStatusCode.ServiceUnavailable, "503-Servidor no disponible. Contactar al administrador", result);
        }
        /// <summary>
        /// Fails the specified code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<TSuccess> Fail(string? code, string? result)
        {
            return new DataResult<TSuccess>(false, HttpStatusCode.ServiceUnavailable, $"{code}-Ocurrió un error en el servidor. Contactar al administrador.", result);
        }

        /// <summary>
        /// Convierte el objeto en un cadena
        /// </summary>     
        public override string ToString()
        {
            return this.ConvertObjectToJson();
        }
    }
}


namespace SupplierPortal.HttpPac.Models
{
    /// <summary>
    /// Representa la respuesta del servicio httpCLient
    /// </summary>
    /// <typeparam name="T">Tipo de respuesta.</typeparam>
    /// <typeparam name="TError">Tipo del error.</typeparam>
    public class DataResult<T>
    {
        /// <summary>
        /// Otiene o establece un valor que indica el resultado <see cref="DataResult{T}"/>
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
        public T? Data { get; set; }
        /// <summary>
        /// Gets or sets the error.
        /// </summary>
        /// <value>
        /// The error.
        /// </value>
        public string? Error { get; set; }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DataResult{T}"/> 
        /// </summary>
        /// <param name="status">El valor de resultado de la petición</param>
        /// <param name="statusCode">El codio de estatus de la petición</param>
        /// <param name="message">Mensaje de salida de la petición</param>
        private DataResult(bool status, HttpStatusCode statusCode, string message) : this(status, statusCode, message, "")
        {

        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="DataResult{T}"/> 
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

                    Data = result.ConvertXMLToObtect<T>();
                    break;
                case HttpStatusCode.Unauthorized: //401
                    Error = result;
                    break;
                case HttpStatusCode.BadRequest: //400
                    Error = result;
                    break;
                case HttpStatusCode.InternalServerError: //500
                    Error = result;
                    break;
                case HttpStatusCode.ServiceUnavailable: //500
                    Error = result;
                    break;
                default:
                    Error = result;
                    break;
            }


        }
        /// <summary>
        /// La solicitud a sido exitosa
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<T> Success(string? result)
        {
            return new DataResult<T>(true, HttpStatusCode.OK, "200-La solicitud a sido exitosa", result);
        }
        /// <summary>
        /// La solicitud ha tenido éxito y se ha creado un nuevo recurso como resultado de ello
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<T> Created(string? result)
        {
            return new DataResult<T>(true, HttpStatusCode.Created, "201-La solicitud ha tenido éxito y se ha creado un nuevo recurso como resultado de ello", result);
        }
        /// <summary>
        /// Solicitud erronea,formato del objeto incorrecto. Contactar al administrador
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<T> BadRequest(string? result)
        {
            return new DataResult<T>(false, HttpStatusCode.BadRequest, "400-Solicitud erronea,formato del objeto incorrecto. Contactar al administrador ", result);
        }
        /// <summary>
        /// Usuario no autorizado,No se ha indicado o es incorrecto el Token JWT de acceso, es necesario volver a iniciar sesión
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<T> Unauthorized(string? result)
        {
            return new DataResult<T>(false, HttpStatusCode.Unauthorized, "401-Usuario no autorizado,No se ha indicado o es incorrecto el Token JWT de acceso, es necesario volver a iniciar sesión. Si persiste el problema contactar al administrador.", result);
        }
        /// <summary>
        ///Error interno del servidor. Contactar al administrador
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<T> InternalServerError(string? result)
        {
            return new DataResult<T>(false, HttpStatusCode.InternalServerError, "500-Error interno. Contactar al administrador", result);
        }
        /// <summary>
        /// Servidor no disponible. Contactar al administrador
        /// </summary>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<T> ServiceUnavailable(string? result)
        {
            return new DataResult<T>(false, HttpStatusCode.ServiceUnavailable, "503-Servidor no disponible. Contactar al administrador", result);
        }
        /// <summary>
        /// Fails the specified code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="result">El resultado o contestación de la petición .</param>
        /// <returns></returns>
        public static DataResult<T> Fail(string? code, string? result)
        {
            return new DataResult<T>(false, HttpStatusCode.ServiceUnavailable, $"{code}-Ocurrió un error en el servidor. Contactar al administrador.", result);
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

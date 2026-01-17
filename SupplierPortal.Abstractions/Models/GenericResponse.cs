

namespace SupplierPortal.Abstractions.Models
{
    /// <summary>
    /// Clase para la salida generica de los servicios
    /// </summary>
    public class GenericResponse
    {
        /// <summary>
        /// Obtiene o establece un valor que indica el resultado <see cref="GenericResponse"/>
        /// </summary>
        [JsonProperty("result")]
        public bool Result { get; set; }
        /// <summary>
        /// Obtiene o establece mensaje de salida
        /// </summary>
        [JsonProperty("message")]
        public string? Message { get; set; }

        public GenericResponse(string message)
        {
            Result = false;
            Message = message;
        }
        public GenericResponse()
        {
            Result = true;
            Message = String.Empty;
        }
        public GenericResponse(bool result,string message)
        {
            Result = result;
            Message = message;
        }
    }
}

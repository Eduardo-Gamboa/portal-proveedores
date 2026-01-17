namespace SupplierPortal.Abstractions.Models
{
    /// <summary>
    ///  Clase para la salida generica T de los servicios
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class GenericResult<T>
    {
        /// <summary>
        /// Obtiene o establece un valor que indica el resultado <see cref="GenericResult{T}"/>
        /// </summary>
        [JsonProperty("result")]
        public bool Result { get; set; }
        /// <summary>
        /// Obtiene o establece direccionario de salida
        /// </summary>
        [JsonProperty("data")]
        public  T Data { get; set; }
        /// <summary>
        /// Obtiene o establece uan lista de errores.
        /// </summary>
        [JsonProperty("errors")]
        public List<string> Errors { get; set; }        

    }
}

namespace SupplierPortal.Abstractions.Models
{
    /// <summary>
    /// Clase para las confifuraciones del pac
    /// </summary>
    public class PACSettings
    {
        /// <summary>
        /// Obtiene o establece la URL del servicio
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// Obtiene o establece el usuario
        /// </summary>
        public string User { get; set; }
        /// <summary>
        /// Obtiene o establece la contraseña.
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// Gets or sets the proxy.
        /// </summary>        
        public bool IsProduction { get; set; }
    }
}

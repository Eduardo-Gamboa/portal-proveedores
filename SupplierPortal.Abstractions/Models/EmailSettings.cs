namespace SupplierPortal.Abstractions.Models
{
    /// <summary>
    /// Clase para configuraciones del correo
    /// </summary>
    public class EmailSettings
    {
        /// <summary>
        /// Obtiene o establece correo que envia.
        /// </summary>        
        public string From { get; set; }
        /// <summary>
        /// Obtiene o establece nombre de quien envía.
        /// </summary>
        public string FromName { get; set; }
        /// <summary>
        /// El servidor para correos electrónicos salientes
        /// </summary>
        public string Server { get; set; }

        /// <summary>
        /// El puerto a utilizar para la comunicación.
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        ///¿Debería utilizarse esta conexión SSL?
        /// </summary>
        public bool UseSsl { get; set; }

        /// <summary>
        ///El nombre de usuario que se utilizará para enviar
        /// </summary>
        public string SenderUsername { get; set; }

        /// <summary>
        /// La contraseña a utilizar para enviar
        /// </summary>
        public string SenderPassword { get; set; }



    }
}

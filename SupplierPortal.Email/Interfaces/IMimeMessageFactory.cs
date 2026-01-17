namespace SupplierPortal.Email.Interfaces
{
    /// <summary>
    /// Implementación para la contrucción del mensaje
    /// </summary>
    public interface IMimeMessageFactory
    {
        /// <summary>
        /// Crea un mensaje con la información mínima requerida
        /// </summary>
        /// <param name="from">La dirección de remitente del mensaje</param>
        /// <param name="fromName">El nombre que se debe utilizar para el remitente</param>
        /// <param name="to">La dirección de destinatario del mensaje</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El contenido del cuerpo HTML</param>
        /// <returns></returns>
        MimeMessage CreateFromMessage(string from, string fromName, string to, string subject, string bodyHtml);

        /// <summary>
        /// Crea un mensaje con contactos CC adicionales
        /// </summary>
        /// <param name="from">La dirección de remitente del mensaje</param>
        /// <param name="fromName">El nombre que se debe usar para el remitente</param>
        /// <param name="to">La dirección de destinatario del mensaje</param>
        /// <param name="cc">La(s) dirección(es) a las que se agregarán los contactos CC</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El contenido del cuerpo HTML</param>
        MimeMessage CreateFromMessage(string from, string fromName, string to, IEnumerable<string> cc, string subject, string bodyHtml);

        /// <summary>
        /// Crea un mensaje con un archivo adjunto
        /// </summary>
        /// <param name="fromAddress">Dirección de remitente del mensaje</param>
        /// <param name="fromName">Nombre que se debe utilizar para el remitente</param>
        /// <param name="toAddress">Dirección de destinatario del mensaje</param>
        /// <param name="cc">Direcciones a las que se agregará una copia</param>
        /// <param name="subject">Asunto del mensaje</param>
        /// <param name="fileContent">Contenido del archivo adjunto</param>
        /// <param name="fileName">Nombre del archivo adjunto</param>
        /// <param name="bodyHtml">Contenido del cuerpo HTML</param>
        MimeMessage CreateFromMessageWithAttachment(string fromAddress, string fromName, string toAddress, IEnumerable<string> cc, string subject, byte[] fileContent, string fileName, string bodyHtml);
    }
}

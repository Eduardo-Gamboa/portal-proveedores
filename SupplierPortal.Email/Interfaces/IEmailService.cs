namespace SupplierPortal.Email.Interfaces
{
    /// <summary>
    /// Representa un servicio que puede enviar mensajes de correo electrónico a los destinatarios
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        Task<bool> SendMessageAsync(string toAddress, string subject, string bodyHtml);

        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        /// <param name="tokens">Una lista de tokens que deben reemplazarse dentro del mensaje de correo electrónico</param>
        Task<bool> SendMessageAsync(string toAddress, string subject, string bodyHtml, List<KeyValuePair<string, string>> tokens);
        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="ccAddressList">Correos electrónicos adicionales en copia</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        Task<bool> SendMessageAsync(string toAddress, IEnumerable<string> ccAddressList, string subject, string bodyHtml);

        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="ccAddressList">Correos electrónicos adicionales en copia</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        /// <param name="tokens">Una lista de tokens que deben reemplazarse dentro del mensaje de correo electrónico</param>
        Task<bool> SendMessageAsync(string toAddress, IEnumerable<string> ccAddressList, string subject, string bodyHtml, List<KeyValuePair<string, string>> tokens);


        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="replyToAddress">La dirección que se utilizará como respuesta</param>
        /// <param name="replyToName">La dirección que se utilizará como respuesta</param>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        Task<bool> SendWithReplyToAsync(string replyToAddress, string replyToName, string toAddress, string subject, string bodyHtml);

        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="replyToAddress">La dirección que se utilizará como respuesta</param>
        /// <param name="replyToName">La dirección que se utilizará como respuesta</param>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        /// <param name="tokens">Una lista de tokens que deben reemplazarse dentro del mensaje de correo electrónico</param>
        Task<bool> SendWithReplyToAsync(string replyToAddress, string replyToName, string toAddress, string subject, string bodyHtml, List<KeyValuePair<string, string>> tokens);

        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="replyToAddress">La dirección que se utilizará como respuesta</param>
        /// <param name="replyToName">La dirección que se utilizará como respuesta</param>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="ccAddressList">Correos electrónicos adicionales en copia</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        Task<bool> SendWithReplyToAsync(string replyToAddress, string replyToName, string toAddress, IEnumerable<string> ccAddressList, string subject, string bodyHtml);

        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="replyToAddress">La dirección que se utilizará como respuesta</param>
        /// <param name="replyToName">La dirección que se utilizará como respuesta</param>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="ccAddressList">Correos electrónicos adicionales en copia</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        /// <param name="tokens">Una lista de tokens que deben reemplazarse dentro del mensaje de correo electrónico</param>
        Task<bool> SendWithReplyToAsync(string replyToAddress, string replyToName, string toAddress, IEnumerable<string> ccAddressList, string subject, string bodyHtml, List<KeyValuePair<string, string>> tokens);

        /// <summary>
        /// Crea un mensaje con un archivo adjunto
        /// </summary>
        /// <param name="toAddress">La dirección de destino del mensaje</param>
        /// <param name="ccAddressList">Las direcciones a las que se agregará una copia</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="fileContent">Contenido del archivo adjunto</param>
        /// <param name="fileName">Nombre del archivo adjunto</param>
        /// <param name="bodyHtml">El contenido del cuerpo HTML</param>
        /// <param name="tokens">Una lista de tokens que se deben reemplazar dentro del mensaje de correo electrónico</param>
        Task<bool> SendMessageWithAttachmentAsync(string toAddress, IEnumerable<string> ccAddressList, string subject, byte[] fileContent, string fileName, string bodyHtml, List<KeyValuePair<string, string>> tokens);
    }
}

namespace SupplierPortal.Email.Services
{
    /// <summary>
    /// Implementacion del servicio  para emvio de correos
    /// </summary>
    /// <seealso cref="SupplierPortal.Email.Interfaces.IEmailService" />
    public class SmtpService : IEmailService
    {
        private readonly IMimeMessageFactory _mimeMessageFactory;
        private readonly IMimeKitService _mimeKitService;
        private readonly IDataSettingsServices _dataSettingsServices;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="SmtpService"/> 
        ///   DI Capable Constructor for SMTP message delivery using MimeKit/MailKit
        /// </summary>
        /// <param name="mimeMessageFactory">Servicio de construcción de mensajes</param>
        /// <param name="mimeKitService">Servicio de configuración</param>
        /// <param name="dataSettingsServices">Configuracion del smtp.</param>
        public SmtpService(IMimeMessageFactory mimeMessageFactory, IMimeKitService mimeKitService, IDataSettingsServices dataSettingsServices)
        {
            _mimeMessageFactory = mimeMessageFactory;
            _mimeKitService = mimeKitService;
            _dataSettingsServices = dataSettingsServices;
        }
        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        public async Task<bool> SendMessageAsync(string toAddress, string subject, string bodyHtml)
        {
            return await SendMessageAsync(toAddress, null, subject, bodyHtml, null);
        }
        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        /// <param name="tokens">Una lista de tokens que deben reemplazarse dentro del mensaje de correo electrónico</param>
        public async Task<bool> SendMessageAsync(string toAddress, string subject, string bodyHtml, List<KeyValuePair<string, string>> tokens)
        {
            return await SendMessageAsync(toAddress, null, subject, bodyHtml, tokens);
        }
        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="ccAddressList">Correos electrónicos adicionales en copia</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        public async Task<bool> SendMessageAsync(string toAddress, IEnumerable<string> ccAddressList, string subject, string bodyHtml)
        {
            return await SendMessageAsync(toAddress, ccAddressList, subject, bodyHtml, null);
        }
        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="ccAddressList">Correos electrónicos adicionales en copia</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        /// <param name="tokens">Una lista de tokens que deben reemplazarse dentro del mensaje de correo electrónico</param>
        public async Task<bool> SendMessageAsync(string toAddress, IEnumerable<string> ccAddressList, string subject, string bodyHtml, List<KeyValuePair<string, string>> tokens)
        {
            try
            {
                var settings = await _dataSettingsServices.GetEmailSettings();
                if(settings == null)
                {
                    await _dataSettingsServices.WriteLog("", "No están configuradas las credenciales de envio de correos");
                    return false;
                }
                if (tokens != null)
                {
                    foreach (var item in tokens)
                    {
                        bodyHtml = bodyHtml.Replace(item.Key, item.Value);
                    }
                }
               
                var toSend = _mimeMessageFactory.CreateFromMessage(settings.From, settings.FromName, toAddress, ccAddressList, subject, bodyHtml);
                await _mimeKitService.SendEmailAsync(toSend);
                return true;
            }
            catch (Exception ex)
            {
                await _dataSettingsServices.WriteLog("", ex);
                return false;
            }
        }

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
        /// <returns></returns>
        public async Task<bool> SendMessageWithAttachmentAsync(string toAddress, IEnumerable<string> ccAddressList, string subject, byte[] fileContent, string fileName, string bodyHtml, List<KeyValuePair<string, string>> tokens)
        {
            try
            {
                var settings = await _dataSettingsServices.GetEmailSettings();
                if (settings == null)
                {
                    await _dataSettingsServices.WriteLog("", "No están configuradas las credenciales de envio de correos");
                    return false;
                }
                if (tokens != null)
                {
                    foreach (var item in tokens)
                    {
                        bodyHtml = bodyHtml.Replace(item.Key, item.Value);
                    }
                }
                
                var toSend = _mimeMessageFactory.CreateFromMessageWithAttachment(settings.From, settings.FromName, toAddress, ccAddressList, subject, fileContent, fileName, bodyHtml);
                await _mimeKitService.SendEmailAsync(toSend);
                return true;
            }
            catch (Exception ex)
            {
                await _dataSettingsServices.WriteLog("", ex);
                return false;
            }
        }
        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="replyToAddress">La dirección que se utilizará como respuesta</param>
        /// <param name="replyToName">La dirección que se utilizará como respuesta</param>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        public async Task<bool> SendWithReplyToAsync(string replyToAddress, string replyToName, string toAddress, string subject, string bodyHtml)
        {
            return await SendWithReplyToAsync(replyToAddress, replyToName, toAddress, null, subject, bodyHtml, null);
        }
        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="replyToAddress">La dirección que se utilizará como respuesta</param>
        /// <param name="replyToName">La dirección que se utilizará como respuesta</param>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        /// <param name="tokens">Una lista de tokens que deben reemplazarse dentro del mensaje de correo electrónico</param>
        public async Task<bool> SendWithReplyToAsync(string replyToAddress, string replyToName, string toAddress, string subject, string bodyHtml, List<KeyValuePair<string, string>> tokens)
        {
            return await SendWithReplyToAsync(replyToAddress, replyToName, toAddress, null, subject, bodyHtml, null);
        }

        /// <summary>
        /// Envía un mensaje al destinatario especificado, con el asunto y el cuerpo proporcionados
        /// </summary>
        /// <param name="replyToAddress">La dirección que se utilizará como respuesta</param>
        /// <param name="replyToName">La dirección que se utilizará como respuesta</param>
        /// <param name="toAddress">Quién recibe el correo electrónico</param>
        /// <param name="ccAddressList">Correos electrónicos adicionales en copia</param>
        /// <param name="subject">El asunto del mensaje</param>
        /// <param name="bodyHtml">El cuerpo del mensaje</param>
        public async Task<bool> SendWithReplyToAsync(string replyToAddress, string replyToName, string toAddress, IEnumerable<string> ccAddressList, string subject, string bodyHtml)
        {
            return await SendWithReplyToAsync(replyToAddress, replyToName, toAddress, ccAddressList, subject, bodyHtml, null);
        }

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
        /// <exception cref="System.ArgumentNullException">replyToAddress</exception>
        public async Task<bool> SendWithReplyToAsync(string replyToAddress, string replyToName, string toAddress, IEnumerable<string> ccAddressList, string subject, string bodyHtml, List<KeyValuePair<string, string>> tokens)
        {
            try
            {
                var settings = await _dataSettingsServices.GetEmailSettings();
                if (settings == null)
                {
                    await _dataSettingsServices.WriteLog("", "No están configuradas las credenciales de envio de correos");
                    return false;
                }
                if (string.IsNullOrEmpty(replyToAddress))
                    throw new ArgumentNullException(nameof(replyToAddress));

                if (tokens != null)
                {
                    foreach (var item in tokens)
                    {
                        bodyHtml = bodyHtml.Replace(item.Key, item.Value);
                    }
                }                
                var toSend = _mimeMessageFactory.CreateFromMessage(settings.From, settings.FromName, toAddress, ccAddressList, subject, bodyHtml);
                if (!string.IsNullOrEmpty(replyToAddress))
                {
                    var address = MailboxAddress.Parse(replyToAddress);
                    if (!string.IsNullOrEmpty(replyToName))
                        address.Name = replyToName;
                    toSend.ReplyTo.Add(address);
                }
                await _mimeKitService.SendEmailAsync(toSend);
                return true;

            }
            catch (Exception ex)
            {
                await _dataSettingsServices.WriteLog("", ex);
                return false;
            }
        }
    }
}

using Microsoft.Extensions.Configuration;
using SupplierPortal.Core.Abstractions;

namespace SupplierPortal.Email.Services
{
    /// <summary>
    /// Implementacion del servicio que realmente procesa mensajes de correo salientes.
    /// </summary>    
    public class MimeKitService : IMimeKitService
    {
        readonly IDataSettingsServices _dataSettingsServices;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="MimeKitService"/> 
        /// </summary>
        /// <param name="dataSettingsServices">Servicio.</param>
        public MimeKitService(IDataSettingsServices dataSettingsServices, IConfiguration configuration)
        {
            _dataSettingsServices = dataSettingsServices;
            _configuration = configuration;
        }
        /// <summary>
        /// Envía un mensaje de correo electrónico
        /// </summary>
        /// <param name="toSend">El mensaje a enviar</param>
        public async Task SendEmailAsync(MimeMessage toSend)
        {
            using var client = new SmtpClient();
            var settings = await _dataSettingsServices.GetEmailSettings();
            await client.ConnectAsync(settings.Server, settings.Port, settings.UseSsl);
            client.AuthenticationMechanisms.Remove("XOAUTH2");
            var passphrase = _configuration["AppKey"];
            var password = EncryptorService.Decrypt(settings.SenderPassword, passphrase);
            await client.AuthenticateAsync(settings.SenderUsername, password);
            var result = await client.SendAsync(toSend);
        }
    }
}

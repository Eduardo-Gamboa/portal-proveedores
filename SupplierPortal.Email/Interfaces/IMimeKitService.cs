namespace SupplierPortal.Email.Interfaces
{
    /// <summary>
    /// Implementación de MimeKit para correos electrónicos salientes
    /// </summary>
    public interface IMimeKitService
    {
        /// <summary>
        /// Envía un mensaje de correo electrónico
        /// </summary>
        /// <param name="toSend">El mensaje a enviar</param>
        Task SendEmailAsync(MimeMessage toSend);
    }
}

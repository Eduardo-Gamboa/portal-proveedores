namespace SupplierPortal.Email.Services
{
    /// <summary>
    /// Implementacion del servicio de creacion del mensaje
    /// </summary>
    /// <seealso cref="SupplierPortal.Email.Interfaces.IMimeMessageFactory" />
    public class MimeMessageFactory : IMimeMessageFactory
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="MimeMessageFactory"/> 
        /// </summary>
        public MimeMessageFactory()
        {
           
        }
        /// <summary>
        /// Creates a message with the minimum required information
        /// </summary>
        /// <param name="from">The from address for the message</param>
        /// <param name="fromName">The name that should be used for the sender</param>
        /// <param name="to">The to address for the message</param>
        /// <param name="subject">The subject of the message</param>
        /// <param name="bodyHtml">The HTML body contents</param>
        /// <returns></returns>
        public MimeMessage CreateFromMessage(string from, string fromName, string to, string subject, string bodyHtml)
        {
            return CreateFromMessage(from, fromName, to, null, subject, bodyHtml);
        }
        /// <summary>
        /// Creates a message with additional CC contacts
        /// </summary>
        /// <param name="from">The from address for the message</param>
        /// <param name="fromName">The name that should be used for the sender</param>
        /// <param name="to">The to address for the message</param>
        /// <param name="cc">The address(ses) to add a CC's</param>
        /// <param name="subject">The subject of the message</param>
        /// <param name="bodyHtml">The HTML body contents</param>
        /// <returns></returns>
        /// <exception cref="System.ArgumentNullException">
        /// from
        /// or
        /// to
        /// or
        /// subject
        /// or
        /// bodyHtml
        /// </exception>
        public MimeMessage CreateFromMessage(string from, string fromName, string to, IEnumerable<string> cc, string subject, string bodyHtml)
        {           
            if (string.IsNullOrEmpty(from))
                throw new ArgumentNullException(nameof(from));
            if (string.IsNullOrEmpty(to) && cc.Any())
                to = cc.First();
            if (string.IsNullOrEmpty(subject))
                throw new ArgumentNullException(nameof(subject));
            //if (string.IsNullOrEmpty(bodyHtml))
            //    throw new ArgumentNullException(nameof(bodyHtml));
            var toSend = new MimeMessage();
            var fromAddress = MailboxAddress.Parse(from);
            if (!string.IsNullOrEmpty(fromName))
            {
                fromAddress.Name = fromName;
            }
            toSend.From.Add(fromAddress);           
            foreach (var email in to.Split (';'))
            {
                if(!string.IsNullOrEmpty (email))
                    toSend.To.Add(MailboxAddress.Parse(email));
            }


            if (cc != null)
            {
                foreach (var item in cc)
                {
                    try
                    {
                        toSend.Cc.Add(MailboxAddress.Parse(item));
                    }
                    catch
                    {
                    }
                }
            }
            toSend.Subject = subject;
            var bodyBuilder = new BodyBuilder { HtmlBody = bodyHtml };
            toSend.Body = bodyBuilder.ToMessageBody();
            return toSend;
        }
        /// <summary>
        /// Creates a message with an attachment
        /// </summary>
        /// <param name="fromAddress">The from address for the message</param>
        /// <param name="fromName">The name that should be used for the sender</param>
        /// <param name="toAddress">The to address for the message</param>
        /// <param name="cc">The address(ses) to add a CC's</param>
        /// <param name="subject">The subject of the message</param>
        /// <param name="fileContent">Attachment Content</param>
        /// <param name="fileName">Attachment file name</param>
        /// <param name="bodyHtml">The HTML body contents</param>
        /// <returns></returns>
        /// <exception cref="System.ArgumentNullException">
        /// fromAddress
        /// or
        /// toAddress
        /// or
        /// subject
        /// or
        /// fileContent
        /// or
        /// fileName
        /// or
        /// bodyHtml
        /// </exception>
        public MimeMessage CreateFromMessageWithAttachment(string fromAddress, string fromName, string toAddress, IEnumerable<string> cc, string subject, byte[] fileContent, string fileName, string bodyHtml)
        {
            if (string.IsNullOrEmpty(fromAddress))
                throw new ArgumentNullException(nameof(fromAddress));
            if (string.IsNullOrEmpty(toAddress))
                throw new ArgumentNullException(nameof(toAddress));
            if (string.IsNullOrEmpty(subject))
                throw new ArgumentNullException(nameof(subject));
            if (fileContent == null)
                throw new ArgumentNullException(nameof(fileContent));
            if (string.IsNullOrEmpty(fileName))
                throw new ArgumentNullException(nameof(fileName));
            if (string.IsNullOrEmpty(bodyHtml))
                throw new ArgumentNullException(nameof(bodyHtml));

            var toSend = new MimeMessage();
            var from = MailboxAddress.Parse(fromAddress);
            if (!string.IsNullOrEmpty(fromName))
            {
                from.Name = fromName;
            }
            toSend.From.Add(from);
            toSend.To.Add(MailboxAddress.Parse(toAddress));
            toSend.Subject = subject;

            //Add CC's if needed
            if (cc != null)
                foreach (var item in cc)
                    try
                    {
                        toSend.Cc.Add(MailboxAddress.Parse(item));
                    }
                    catch (Exception ex)
                    {
                    }
            var bodyBuilder = new BodyBuilder { HtmlBody = bodyHtml };
            bodyBuilder.Attachments.Add(fileName, fileContent);
            toSend.Body = bodyBuilder.ToMessageBody();
            return toSend;
        }
    }
}

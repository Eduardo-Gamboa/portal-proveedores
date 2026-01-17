using System.Text.RegularExpressions;
using System.Xml.Schema;

namespace SupplierPortal.Abstractions.Models
{
    public class RestorePasswordModel
    {
        const string PATTERN = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&_\-])[A-Za-z\d@$!%*?&_\-]{8,25}$";
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;

        public bool AccomplishPolicy
        {
            get
            {
                return Regex.IsMatch(Password, PATTERN);
            }
        }

        public bool IsValid
        {
            get
            {
                return Password != string.Empty && ConfirmPassword == Password && AccomplishPolicy;
            }
        }

        public string? ErrorMessage
        {
            get
            {
                if (!AccomplishPolicy) return "La contraseña debe tener:\nAl menos una letra mayúscula\nAl menos una letra minúscula\nAl menos un número\nAl menos un caractér especial\nLongitud entre 8 y 25 caractéres";
                if (ConfirmPassword != Password) return "Las contraseñas no coinciden";
                return null;
            }
        }

        public bool ShowValidationMessage
        {
            get
            {
                return Password is not null && Password != (string.Empty);
            }
        }
    }
}

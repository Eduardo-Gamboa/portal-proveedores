namespace SupplierPortal.Abstractions.Models
{
    public class LoginModel
    {
        public String Username { get; set; } = string.Empty;
        public String Password { get; set; } = string.Empty;

        public bool IsInvalid
        {
            get
            {
                return Username.Equals(string.Empty) || Password.Equals(string.Empty);
            }
        }
    }
}

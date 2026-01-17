namespace SupplierPortal.ProviderData.Options
{
    /// <summary>
    /// 
    /// </summary>
    public class ConnectionSettings
    {
        /// <summary>
        /// The section key
        /// </summary>
        public const string SectionKey = "ConnectionStrings";
        /// <summary>
        /// Obtiene o establece the database connection.
        /// </summary>
        /// <value>
        /// The database connection.
        /// </value>
        public string? DBConnection { get; set; }
    }
}

namespace SupplierPortal.ProviderData.ADONET.Utilities
{
    /// <summary>
    /// 
    /// </summary>
    public class Property
    {
        /// <summary>
        /// Obtiene o establece the field identifier.
        /// </summary>
        /// <value>
        /// The field identifier.
        /// </value>
        public int FieldId { get; set; }
        /// <summary>
        /// Obtiene o establece the type of the data.
        /// </summary>
        /// <value>
        /// The type of the data.
        /// </value>
        public Type DataType { get; set; }
        /// <summary>
        /// Obtiene o establece the name of the type.
        /// </summary>
        /// <value>
        /// The name of the type.
        /// </value>
        public string TypeName { get; set; }
        /// <summary>
        /// Obtiene o establece the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

    }
}

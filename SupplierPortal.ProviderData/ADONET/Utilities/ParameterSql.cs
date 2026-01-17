namespace SupplierPortal.ProviderData.ADONET.Utilities
{
    /// <summary>
    /// 
    /// </summary>
    public class ParameterSql
    {
        /// <summary>
        /// Obtiene o establece the parameter.
        /// </summary>
        /// <value>
        /// The parameter.
        /// </value>
        public string Parameter { get; set; }
        /// <summary>
        /// Obtiene o establece the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public object Value { get; set; }
        /// <summary>
        /// Obtiene o establece the name of the type.
        /// </summary>
        /// <value>
        /// The name of the type.
        /// </value>
        public string TypeName { get; set; }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ParameterSql"/> 
        /// </summary>
        /// <param name="parameter">The parameter.</param>
        /// <param name="value">The value.</param>
        public ParameterSql(string parameter, object value)
        {
            Parameter = parameter;
            Value = value;
        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ParameterSql"/> 
        /// </summary>
        /// <param name="parameter">The parameter.</param>
        /// <param name="value">The value.</param>
        /// <param name="typeName">Name of the type.</param>
        public ParameterSql(string parameter, object value, string typeName)
        {
            Parameter = parameter;
            Value = value;
            TypeName = typeName;
        }
    }
}

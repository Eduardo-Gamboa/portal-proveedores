namespace SupplierPortal.ProviderData.ADONET.Utilities
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <seealso cref="SupplierPortal.ProviderData.ADONET.Utilities.Property" />
    public class PropertyValue<T> : Property
    {
        /// <summary>
        /// Obtiene o establece the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public T Value { get; set; }

        /// <summary>
        /// Performs an implicit conversion from <see cref="PropertyValue{System.Byte[]}"/> to <see cref="PropertyValue{T}"/>.
        /// </summary>
        /// <param name="v">The v.</param>
        /// <returns>
        /// The result of the conversion.
        /// </returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public static implicit operator PropertyValue<T>(PropertyValue<byte[]> v)
        {
            throw new NotImplementedException();
        }
    }
}

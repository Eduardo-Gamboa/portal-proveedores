namespace SupplierPortal.ProviderData.Interfaces
{
    /// <summary>
    ///  Representa el servicio para
    /// </summary>
    public interface IDbConnectContext
    {
        /// <summary>
        /// Stores the procedure execute scalar.
        /// </summary>
        /// <param name="storeName">Name of the store.</param>
        /// <param name="IEnmSqlParameters">The i enm SQL parameters.</param>
        /// <returns></returns>
        object? StoreProcedureExecuteScalar(string storeName, IEnumerable<ParameterSql>? IEnmSqlParameters);
        /// <summary>
        /// Stores the procedure execute scalar.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="storeName">Name of the store.</param>
        /// <param name="IEnmSqlParameters">The i enm SQL parameters.</param>
        /// <returns></returns>
        T StoreProcedureExecuteScalar<T>(string storeName, IEnumerable<ParameterSql> IEnmSqlParameters);
        /// <summary>
        /// Stores the procedure execute scalar.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="storeName">Name of the store.</param>
        /// <returns></returns>
        T StoreProcedureExecuteScalar<T>(string storeName);
        /// <summary>
        /// Gets the generic collection data reader with sp.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="IEnumSqlParameters">The i enum SQL parameters.</param>
        /// <returns></returns>
        List<T> GetGenericCollectionDataReaderWithSP<T>(string query, IEnumerable<ParameterSql> IEnumSqlParameters) where T : class, new();

    }
}

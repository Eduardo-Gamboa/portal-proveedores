namespace SupplierPortal.ProviderData.ADONET.Utilities
{
    /// <summary>
    /// 
    /// </summary>
    internal class Switch
    {
        /// <summary>
        /// Gets the object.
        /// </summary>
        /// <value>
        /// The object.
        /// </value>
        public Object Object { get; private set; }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="Switch"/> 
        /// </summary>
        /// <param name="poObjeto">The po objeto.</param>
        public Switch(Object poObjeto)
        {
            Object = poObjeto;
        }
    }
}

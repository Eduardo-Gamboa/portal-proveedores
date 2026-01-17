namespace SupplierPortal.ProviderData.ADONET.Utilities
{
    /// <summary>
    /// 
    /// </summary>
    internal static class ExtesionSwitch
    {
        /// <summary>
        /// Cases the specified a.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="s">The s.</param>
        /// <param name="a">a.</param>
        /// <returns></returns>
        public static Switch Case<T>(this Switch s, Action<T> a) where T : class
        {
            return Case(s, o => true, a, false);
        }
        /// <summary>
        /// Cases the specified a.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="s">The s.</param>
        /// <param name="a">a.</param>
        /// <param name="fallThrough">if set to <c>true</c> [fall through].</param>
        /// <returns></returns>
        public static Switch Case<T>(this Switch s, Action<T> a, bool fallThrough) where T : class
        {
            return Case(s, o => true, a, fallThrough);
        }
        /// <summary>
        /// Cases the specified c.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="s">The s.</param>
        /// <param name="c">The c.</param>
        /// <param name="a">a.</param>
        /// <returns></returns>
        public static Switch Case<T>(this Switch s, Func<T, bool> c, Action<T> a) where T : class
        {
            return Case(s, c, a, false);
        }
        /// <summary>
        /// Cases the specified c.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="poObject">The po object.</param>
        /// <param name="c">The c.</param>
        /// <param name="a">a.</param>
        /// <param name="fallThrough">if set to <c>true</c> [fall through].</param>
        /// <returns></returns>
        public static Switch Case<T>(this Switch poObject, Func<T, bool> c, Action<T> a, bool fallThrough) where T : class
        {
            T t;
            if (poObject == null)
            {
                return null;
            }
            t = poObject.Object as T;
            if (t != null)
            {
                if (c(t))
                {
                    a(t);
                    return fallThrough ? poObject : null;
                }
            }

            return poObject;
        }
    }

}

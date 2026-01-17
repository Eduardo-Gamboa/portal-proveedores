namespace SupplierPortal.Helpers
{
    /// <summary>
    /// Clase auxiliar para extender eventos de javascript en el lado del servidor
    /// </summary>
    public static class IJSRuntimersExtensionMethods
    {
        /// <summary>
        /// Inicia el envento de tiempo inactivo en pantalla.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsRuntime">Runtime JS</param>
        /// <param name="dotNetObjectReference">Referencia al objeto de DotNet</param>
        /// <returns></returns>
        public static async ValueTask InitializedTimer<T>(this IJSRuntime jsRuntime, DotNetObjectReference<T> dotNetObjectReference) where T : class
        {
            await jsRuntime.InvokeVoidAsync("timerInactive", dotNetObjectReference);
        }
    }
}

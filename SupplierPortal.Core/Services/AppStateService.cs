using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace SupplierPortal.Core.Services
{
    /// <summary>
    /// Clase para almancenar el estado en un protected local storage
    /// </summary>
    public class AppStateService
    {
        private readonly ProtectedLocalStorage _protectedLocalStorage;
        /// <summary>
        /// Initializes a new instance of the <see cref="AppStateService"/> class.
        /// </summary>
        /// <param name="protectedLocalStorage">The protected local storage.</param>
        public AppStateService(ProtectedLocalStorage protectedLocalStorage)
        {
            _protectedLocalStorage = protectedLocalStorage;
        }
        /// <summary>
        /// Saves the state asynchronous.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public async Task SaveStateAsync<T>(string key, T value)
        {
            await _protectedLocalStorage.SetAsync(key, value);
        }
        /// <summary>
        /// Gets the state asynchronous.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        public async Task<T> GetStateAsync<T>(string key)
        {
            var result = await _protectedLocalStorage.GetAsync<T>(key);
            return result.Success ? result.Value : default;
        }
        /// <summary>
        /// Removes the state asynchronous.
        /// </summary>
        /// <param name="key">The key.</param>
        public async Task RemoveStateAsync(string key)
        {
            await _protectedLocalStorage.DeleteAsync(key);
        }
    }
}

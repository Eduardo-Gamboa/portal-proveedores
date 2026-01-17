namespace SupplierPortal.Abstractions.Exceptions
{
    /// <summary>
    /// Clase auxiliar para manejo de excepciones
    /// </summary>
    public static class ExceptionHelper
    {
        /// <summary>
        /// Reduccion para un try cath usando funciones.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="function">The function.</param>
        /// <returns></returns>
        public static async Task<GenericResponse> Try<T>(Func<Task<GenericResponse>> function)
        {
            try
            {
                return await function();
            }
            catch (Exception ex)
            {
                return new GenericResponse()
                {
                    Result = false,
                    Message = ex.Message
                };
            }
        }
    }
}

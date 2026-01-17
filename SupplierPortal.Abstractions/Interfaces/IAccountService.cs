using Microsoft.AspNetCore.Http;

namespace SupplierPortal.Abstractions.Interfaces
{
    /// <summary>
    /// Representa el servicio para manejo de usuarios
    /// </summary>
    public interface IAccountService
    {
        /// <summary>
        /// Valida las credenciales de un usario
        /// </summary>
        /// <param name="username">usuario</param>
        /// <param name="password">contraseña</param>
        /// <returns></returns>
        Task<SpValidateUserResponse?> ValidateUser(HttpContext httpContext, string username, string password);

        /// <summary>
        /// Obtiene el usuario en base al UserId contenido en el claim de la sesion.
        /// </summary>
        /// <returns>User or default</returns>
        Task<User?> GetUser();

        /// <summary>
        /// Cierra la sesion eliminando el cookie
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        Task SignOut(HttpContext httpContext);

        /// <summary>
        /// Asigna un token unico para el reestablecimiento de contraseña y envia un correo con un link firmado con dicho token
        /// para que el usuario reestablezca su contraseña.
        /// </summary>
        /// <returns></returns>
        Task<string?> ForgotPassword(string Username);

        /// <summary>
        /// Valida el token de recuperacion de contraseña
        /// </summary>
        /// <param name="token">Token de recuperacion</param>
        /// <returns></returns>
        Task<bool> ValidateToken(string? token, int UserId);

        /// <summary>
        /// Establece una nueva contraseña y elimina el token de recuperacion si es que este existe.
        /// </summary>
        /// <param name="UserId"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        Task<string?> SetPassword(int UserId, string Password);

        Task<GenericResponse> AddSAPUser(User sapUsers);
        Task<List<SAPBusinessPartner>?> FilterSAPUsers(List<SAPBusinessPartner> users, string name, string user);

    }
}

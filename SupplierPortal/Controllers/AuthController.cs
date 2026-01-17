using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierPortal.Abstractions.Exceptions;
using SupplierPortal.Abstractions.Models;
using System;

namespace SupplierPortal.Controllers
{
    [ApiController]
    [Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AuthController> _logger;
        public AuthController(IAccountService accountService, ILogger<AuthController> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }

        /// <summary>
        /// Inicia sesion y regresa el cookie de esta.
        /// </summary>
        /// <param name="loginModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.Route("Login")]
        public async Task<IActionResult> LogIn([FromBody] LoginModel loginModel)
        {
            var response = (await _accountService.ValidateUser(HttpContext, loginModel.Username, loginModel.Password));
            if (response is not null)
            {
                return response.Autenticado ? Ok(new ValidateUserHttpResponse { Message = "Inicio de sesion exitoso", Authorized = true }) : Unauthorized(new ValidateUserHttpResponse { Message = response.Message, Authorized = false });
            }
            return Unauthorized(new ValidateUserHttpResponse { Message = "Error interno", Authorized = false });
        }

        /// <summary>
        /// Cierra la sesion y envia el cookie para ser eliminado en el navegador.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.Route("Logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _accountService.SignOut(HttpContext);
            Response.Cookies.Append("AuthCookie", "", new CookieOptions
            {
                Expires = DateTime.UtcNow.AddDays(-1), // Fecha en el pasado para eliminarla
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Secure = true
            });
            return Ok(new { message = "Sesión cerrada exitosamente" });
        }

        /// <summary>
        /// Genera un token de recuperacion para un usuario dado 
        /// y envia un correo con un link de reestablecimiento de contraseña firmado con dicho token.
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.Route("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordModel Model)
        {
            try
            {
                return Ok(await _accountService.ForgotPassword(Model.Username));
            }
            catch (ForgotPasswordUserNotFoundException exception)
            {
                _logger.LogError($"La cuenta '{Model.Username}' no existe");
                return NotFound(exception.Message);
            }
            catch (BloquedUserException exception)
            {
                _logger.LogError($"Usuario'{Model.Username}': {exception.Message}");
                return NotFound(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return StatusCode(500, "Ocurrió un error inesperado.");
            }
        }

        /// <summary>
        /// Reestablece la contraseña de un usuario dado.
        /// </summary>
        /// <param name="UserId"></param>
        /// <param name="Model"></param>
        /// <returns></returns>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.Route("RestorePassword/{UserId}")]
        public async Task<IActionResult> RestorePassword(int UserId, [FromBody] RestorePasswordModel Model)
        {
            try
            {
                if (await _accountService.ValidateToken(Model.Token, UserId))
                {
                    return Ok(await _accountService.SetPassword(UserId, Model.Password));
                }
                else
                {
                    return Forbid();
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return StatusCode(500, "Ocurrió un error inesperado.");
            }
        }
    }
}

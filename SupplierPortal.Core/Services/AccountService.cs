using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SupplierPortal.Abstractions.Enums;
using SupplierPortal.Abstractions.Exceptions;
using SupplierPortal.Abstractions.Helpers;
using SupplierPortal.Email.Interfaces;
using SupplierPortal.Email.Models;
using SupplierPortal.Email.Services;
using System.Security.Claims;
using System.Security.Cryptography;

namespace SupplierPortal.Core.Services
{
    /// <summary>
    /// Implementación del servicio para manejo de usaurios
    /// </summary>
    /// <seealso cref="SupplierPortal.Abstractions.Interfaces.IAccountService" />
    public class AccountService : IAccountService
    {
        readonly IDbConnectContext _dbConnectContext;
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AccountService> _logger;
        private readonly IMemoryCache _cache;
        private readonly IEmailService _emailService;
        private readonly TemplateRendererService _templateRendererService;
        private readonly LoginBinnacleService _loginBinnacleService;
        private const string MAX_LOGIN_ATTEMPTS_KEY = "MAX_INTENTOS_INICIO_SESION";
        private const string EXPIRATION_TIME_PARAM_KEY = "TIEMPO_EXPIRACION_TOKEN_RECUPERACION";

        private readonly IDataSettingsServices _dataSettingsServices;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private string ExpirationTime;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="AccountService"/> 
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public AccountService(IDbConnectContext dbConnectContext,
            AuthenticationStateProvider authenticationStateProvider,
            IConfiguration configuration,
            ILogger<AccountService> logger,
            IMemoryCache cache,
            IEmailService emailService,
            IDataSettingsServices dataSettings,
            IHttpContextAccessor httpContextAccessor,
            TemplateRendererService templateRendererService,
            LoginBinnacleService loginBinnacleService
            )
        {
            _dbConnectContext = dbConnectContext;
            _authenticationStateProvider = authenticationStateProvider;
            _configuration = configuration;
            _logger = logger;
            _cache = cache;
            _emailService = emailService;
            _templateRendererService = templateRendererService;
            _loginBinnacleService = loginBinnacleService;
            _dataSettingsServices = dataSettings;
            _httpContextAccessor = httpContextAccessor;
            _ = InitData();
        }

        /// <summary>
        /// Inicializa los datos de la configuracion del sistema
        /// </summary>
        /// <returns></returns>
        private async Task InitData()
        {
            ExpirationTime = (await _dataSettingsServices.GetParameter(EXPIRATION_TIME_PARAM_KEY) ?? new Parameter() { Name = MAX_LOGIN_ATTEMPTS_KEY, Value = "15"}).Value;
        }

        /// <summary>
        ///Valida las credenciales a un usuario
        /// </summary>
        /// <param name="userName">Usuario</param>
        /// <param name="password">Contraseña</param>
        /// <returns></returns>
        public async Task<SpValidateUserResponse?> ValidateUser(HttpContext httpContext, string userName, string password)
        {
            spValidateUser validar = new(_dbConnectContext)
            {
                UserName = userName,
                Password = password
            };
            var response = await validar.GetList<SpValidateUserResponse>();
            var result = response?.FirstOrDefault();
            if (result is not null && result.Id != 0)
            {
                var memory = _cache.GetOrCreate(userName, entry =>
                {
                    entry.SlidingExpiration = TimeSpan.FromMinutes(10);
                    return new LoginAttemptMemoryItem() { Attempts = 0 };
                }) ?? new LoginAttemptMemoryItem { Attempts = 0 };
                if (result.Autenticado)
                {
                    var identityModel = new IdentityModel
                    {
                        Id = result.Id,
                        RolId = result.RolId,
                        Username = result.Usuario,
                        Email = result.Correo
                    };

                    var claims = new List<Claim> {
                    new Claim(ClaimTypes.NameIdentifier, identityModel.Id.ToString()),
                    new Claim(ClaimTypes.Email, identityModel.Email),
                    new Claim(ClaimTypes.Name, identityModel.Username),
                    new Claim(ClaimTypes.Role, identityModel.RolId.ToString())
                };
                    var identity = new ClaimsIdentity(claims, "CustomCookieAuth");
                    var principal = new ClaimsPrincipal(identity);
                    await httpContext.SignInAsync("CustomCookieAuth", principal);
                    _cache.Remove(userName);
                    await _loginBinnacleService.RegisterEvent(result.Id, LoginAttemptTypes.AUTHORIZED);
                }
                else if (!result.Bloqueado)
                {
                    var maxAttempts = (await _dataSettingsServices.GetParameter(MAX_LOGIN_ATTEMPTS_KEY) ?? new Parameter() { Name = MAX_LOGIN_ATTEMPTS_KEY, Value = "3"} ).Value;
                    memory.Attempts++;
                    if (memory.Attempts == Convert.ToInt32(maxAttempts))
                    {
                        var spBlockUser = new spBlockUser(_dbConnectContext) { UserId = result.Id };
                        await spBlockUser.GetList<dynamic>();
                        _cache.Remove(userName);
                    }
                    await _loginBinnacleService.RegisterEvent(result.Id, LoginAttemptTypes.NOT_AUTHORIZED);
                }
            }
            return result ?? default;
        }

        /// <summary>
        /// Cierra la session en ASP Net Core identity.
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public async Task SignOut(HttpContext httpContext)
        {
            await httpContext.SignOutAsync("CustomCookieAuth");
        }

        /// <summary>
        /// Obtiene el usuario de la seison.
        /// </summary>
        /// <returns></returns>
        public async Task<User?> GetUser()
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            var userId = user?.FindFirst(claim => claim.Type == ClaimTypes.NameIdentifier)?.Value ?? default;
            if (userId is not null)
            {
                spGetUser storedProcedure = new spGetUser(_dbConnectContext)
                {
                    UserId = userId
                };
                var dataset = await storedProcedure.GetList<User>();
                return dataset?.FirstOrDefault() ?? default;
            }
            return default;
        }

        /// <summary>
        /// Inserta un nuevo usuario importado desde SAP
        /// </summary>
        /// <param name="sapUser"></param>
        /// <returns></returns>
        public async Task<GenericResponse> AddSAPUser(User sapUser)
        {
            try
            {
                spAddUsers storedProcedure = new spAddUsers(_dbConnectContext)
                {
                    Users = sapUser.ConvertObjectToJson()
                };
                var result = await storedProcedure.GetData<User>();
                if (result == null)
                    return new GenericResponse(storedProcedure.GetErrors());
                if (!result.Result)
                    return new GenericResponse(result.Message);
                var sendEmail = await SendEmailAddNewSapUser(result);
                if (!string.IsNullOrEmpty (sendEmail))
                    return new GenericResponse(sendEmail);
                return new GenericResponse()
                {
                    Message = $"Usuario guardado exitósamente."
                };
            }
            catch (Exception ex)
            {
                return new GenericResponse(ex.Message);
            }

        }

        /// <summary>
        /// Envia un email de notificacion a un nuevo usuario.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private async Task<string> SendEmailAddNewSapUser(User user)
        {
            try
            {
                string token = ExtensionStrings.GetRandomToken();
                spAssignToken spAssignToken = new spAssignToken(_dbConnectContext)
                {
                    Token = token,
                    UserId = user.Id
                };
                spAssignToken.Execute<dynamic>();                
                var emailBody = await _templateRendererService.RenderViewToStringAsync(new AddSapUserTemplateModel
                {
                    Name = $"{user.Usuario}-{user.Nombre}",
                    Url = $"{GetServerUrl()}restore-password/{user.Id}?token={token}",
                    ExpirationTime = ExpirationTime
                });
                var parameter0 = await _dataSettingsServices.GetParameter("EmailTestImportUser");
                bool result;
                if (parameter0 != null && !String.IsNullOrEmpty(parameter0.Value))
                    result = await _emailService.SendMessageAsync(parameter0.Value, "Alta de usuario", emailBody);
                else
                    result = await _emailService.SendMessageAsync(user.Correo, "Alta de usuario", emailBody);
                if (!result)
                    return "Error al enviar el correo de alta de usuario";
                return "";
            }
            catch(Exception ex)
            {
                await _dataSettingsServices.WriteLog(user.Usuario, ex);
                return ex.Message;
            }
        }

        /// <summary>
        /// Obtiene el url de implementacion del sistema
        /// </summary>
        /// <returns></returns>
        private string GetServerUrl()
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            if (request == null)
                return _configuration["ApiBaseAddress"];
            return $"{request.Scheme}://{request.Host}/";
        }

        /// <summary>
        /// Filtra los usuarios obtenidos del API de SAP
        /// </summary>
        /// <param name="users"></param>
        /// <param name="name"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<List<SAPBusinessPartner>?> FilterSAPUsers(List<SAPBusinessPartner> users, string name, string user)
        {
            spFilterSapUsers storedProcedure = new spFilterSapUsers(_dbConnectContext)
            {
                SapUsers = users.ConvertObjectToJson(),
                User = user == null ? "": user,
                Name = name == null ? "" : name
            };
            return await storedProcedure.GetList<SAPBusinessPartner>();
            
        }
        /// <summary>
        /// Genera y asigna un token de recuperacion de contraseña a un usuario dado. Posteriormente envia un correo con un link de recuperacion.
        /// </summary>
        /// <param name="Username"></param>
        /// <returns>Retorna el correo masked al cual se envio el link de recuperacion</returns>
        /// <exception cref="ForgotPasswordUserNotFoundException"></exception>
        public async Task<string?> ForgotPassword(string Username)
        {
            try
            {
                byte[] randomBytes = new byte[16];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(randomBytes);
                }

                string token = Convert.ToBase64String(randomBytes).Replace("/", "_").Replace("+", "-");

                spGetUserByUsername spGetUserByUsername = new spGetUserByUsername(_dbConnectContext)
                {
                    Username = Username
                };
                User? user = (await spGetUserByUsername.GetList<User>()).FirstOrDefault();
                if (user is not null)
                {
                    if (user.Bloqueado) throw new BloquedUserException("Usuario bloqueado");
                    if (!user.Estado) throw new BloquedUserException("Usuario inactivo");
                    spAssignToken spAssignToken = new spAssignToken(_dbConnectContext)
                    {
                        Token = token,
                        UserId = user.Id
                    };
                    await spAssignToken.GetList<dynamic>();
                    string ApiBaseUrl = _configuration["ApiBaseAddress"];
                    string restoreUrl = $"{ApiBaseUrl}restore-password/{user.Id}?forgotten=true&token={token}";

                    var emailBody = await _templateRendererService.RenderViewToStringAsync("RestorePasswordEmailTemplate", new RestorePasswordEmailTemplateModel { User = user, Url = restoreUrl, ExpirationTime = ExpirationTime });

                    var result = await _emailService.SendMessageAsync(user.Correo, "Reestablecimiento de contraseña", emailBody);
                    if(!result)
                    {
                        throw new Exception("Error al intentar enviar el correo dereestablecimiento de contraseña");
                    }
                    var parts = user.Correo.Split('@');
                    if (parts.Length != 2) return user.Correo; // Validación básica

                    string username = parts[0];
                    string domain = parts[1];

                    // Si el nombre de usuario es menor o igual a 2 caracteres, ocúltalo todo.
                    string maskedUser = username.Length > 2
                        ? $"{username[0]}{new string('*', username.Length - 2)}{username[^1]}"
                        : new string('*', username.Length);

                    return $"{maskedUser}@{domain}";
                }
                else
                {
                    throw new ForgotPasswordUserNotFoundException("La cuenta no existe");
                }
            }
            catch (ForgotPasswordUserNotFoundException exception)
            {
                throw exception;
            }
            catch (BloquedUserException exception)
            {
                throw exception;
            }
            catch (Exception exception)
            {
                await _dataSettingsServices.WriteLog(Username, exception);
                throw new Exception("Error al intentar solicitar un reestablecimiento de contraseña", exception);
            }
        }

        /// <summary>
        /// Valida el token de recuperacion
        /// </summary>
        /// <param name="Token"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public async Task<bool> ValidateToken(string? Token, int UserId)
        {
            try
            {
                if (Token is null || Token == string.Empty) return false;
                var spGetRestoreToken = new spGetRestoreToken(_dbConnectContext)
                {
                    UserId = UserId
                };
                var result = (await spGetRestoreToken.GetList<SpGetRestoreTokenResponse>()).FirstOrDefault();
                if (result is null || result.TokenRecuperacion != Token || result.Expirado) return false;
                return true;
            }
            catch (Exception exception)
            {
                await _dataSettingsServices.WriteLog($"{UserId}", exception);
                _logger.LogError("Error interno al validar el token de recuperacion: " + exception.Message);
                return false;
            }
        }

        /// <summary>
        /// Asigna un nuevo password a un usuario dado
        /// </summary>
        /// <param name="UserId"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public async Task<string?> SetPassword(int UserId, string Password)
        {
            try
            {
                var spSetPassword = new spSetPassword(_dbConnectContext)
                {
                    UserId = UserId,
                    Password = Password
                };
                await spSetPassword.GetList<dynamic>();
                return "Reestablecimos su contraseña";
            }
            catch (Exception exception)
            {
                await _dataSettingsServices.WriteLog($"{UserId}", exception);
                _logger.LogError("Error interno al intentar reestablecer la contraseña: " + exception.Message);
                return default;
            }
        }
    }
}

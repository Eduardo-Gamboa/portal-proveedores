using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Services
{
    public class LoginBinnacleService
    {
        readonly IDbConnectContext _dbConnectContext;
        private readonly ILogger<LoginBinnacleService> _logger;
        public LoginBinnacleService(IDbConnectContext dbConnectContext, ILogger<LoginBinnacleService> logger)
        {
            _dbConnectContext = dbConnectContext;
            _logger = logger;
        }
        public async Task RegisterEvent(int UserId, string type)
        {
            try
            {
                var spInsertLoginBinacle = new spInsertLoginBinacle(_dbConnectContext) { UserId = UserId, Type = type };
                var result = await spInsertLoginBinacle.GetList<dynamic>();
            }
            catch (Exception)
            {
                _logger.LogError($"Hubo un error inesperado al insertar el evento de inicio de sesion en la bitacora: ID de usuario {UserId}");
                throw;
            }
            
        }
    }
}

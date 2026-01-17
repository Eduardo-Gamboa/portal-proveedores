using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupplierPortal.Core.Abstractions;

namespace SupplierPortal.Controllers
{
    public class CryptModel
    {
        public string Value { get; set; }
    }

    [Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
    [ApiController]
    public class CryptController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CryptController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.Route("")]
        public IActionResult GetCrypted([FromBody] CryptModel model)
        {
            var passphrase = _configuration["AppKey"];
            return Ok($"OK: {EncryptorService.Encrypt(model.Value, passphrase)}");
        }
    }
}

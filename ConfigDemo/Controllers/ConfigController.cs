using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ConfigDemo.Models;

namespace ConfigDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MySettings _mySettings;

        public ConfigController(IConfiguration configuration, IOptions<MySettings> mySettings)
        {
            _configuration = configuration;
            _mySettings = mySettings.Value;
        }

        [HttpGet]
        public IActionResult Get()
        {
            // Manual reading using IConfiguration
            var manualSettings = new
            {
                ApplicationName = _configuration["MySettings:ApplicationName"],
                Version = _configuration["MySettings:Version"],
                MaxItems = int.Parse(_configuration["MySettings:MaxItems"] ?? "0")
            };

            // Reading via Options pattern
            var optionsSettings = _mySettings;

            return Ok(new
            {
                ReadManually = manualSettings,
                ReadUsingOptionsPattern = optionsSettings
            });
        }
    }
}

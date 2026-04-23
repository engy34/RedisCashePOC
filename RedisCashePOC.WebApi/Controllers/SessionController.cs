using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RedisCashePOC.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        [HttpPost("set")]
        public IActionResult Set([FromQuery] string key, [FromQuery] string value)
        {
            HttpContext.Session.SetString(key, value);
            return Ok(new { message = $"'{key}' stored in Redis session." });
        }
        [HttpGet("get")]
        public IActionResult Get([FromQuery] string key)
        {
            var value = HttpContext.Session.GetString(key);
            return value is null ? NotFound() : Ok(new { key, value });
        }

        [HttpDelete("clear")]
        public IActionResult Clear()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Session cleared from Redis." });
        }
    }
}

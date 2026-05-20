using Microsoft.AspNetCore.Mvc;

namespace order_service.Controllers
{
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "UP",
                service = "order_service"
            });
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace LaCazuelaChapina.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { Message = "API La Cazuela Chapina funcionando" });
        }
    }
}
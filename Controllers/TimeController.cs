using Microsoft.AspNetCore.Mvc;
using Aula_API.Models;

namespace Aula_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TimeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var time = new Time();
            return Ok(time.Lista);
        }
    }
}
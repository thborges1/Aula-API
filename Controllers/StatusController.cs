using Microsoft.AspNetCore.Mvc;
using Aula_API.Models;

namespace Aula_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var status = new Status();
            return Ok(status.Mensagem);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Aula_API.Models;

namespace Aula_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CarroController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var carro = new Carro();
            return Ok(carro.Lista);
        }
    }
}
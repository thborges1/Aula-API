using Microsoft.AspNetCore.Mvc;
using Aula_API.Models;

namespace Aula_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CidadeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var cidade = new Cidade();
            return Ok(cidade.Nome);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Aula_API.Models;

namespace Aula_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilmeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var filme = new Filme();
            return Ok(filme.Lista);
        }
    }
}
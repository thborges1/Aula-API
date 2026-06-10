using Microsoft.AspNetCore.Mvc;
using Aula_API.Models;

namespace Aula_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LivroController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var livro = new Livro();
            return Ok(livro.Lista);
        }
    }
}
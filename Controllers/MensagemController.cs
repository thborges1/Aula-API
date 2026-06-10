using Microsoft.AspNetCore.Mvc;
using Aula_API.Models;

namespace Aula_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MensagemController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var mensagem = new Mensagem();
            return Ok(mensagem.Texto);
        }
    }
}
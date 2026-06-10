using Microsoft.AspNetCore.Mvc;
using Aula_API.Models;
using Aula_API.Models.Aula_API.Models;

namespace Aula_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlunoController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var aluno = new Aluno();
            return Ok(aluno.Lista);
        }
    }
}
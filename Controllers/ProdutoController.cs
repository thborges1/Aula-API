using Microsoft.AspNetCore.Mvc;
using Aula_API.Models;

namespace Aula_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProdutoController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var produto = new Produto();
            return Ok(produto.Lista);
        }
    }
}
 
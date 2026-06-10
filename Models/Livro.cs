using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_API.Models
{
    public class Livro
    {
        public List<string> Lista { get; set; } = new List<string>
        {
            "Clean Code",
            "Dom Casmurro",
            "O Hobbit"
        };
    }
}
# Atividade 08/06 - WEB API GET com Models

API REST desenvolvida em **.NET 8** com controllers organizados seguindo o padrão **MVC**, separando os dados (Models) da lógica de rota (Controllers).

---

## Estrutura do Projeto

```
Aula_API/
├── Controllers/
│   ├── ProdutoController.cs
│   ├── AlunoController.cs
│   ├── CarroController.cs
│   ├── CidadeController.cs
│   ├── MensagemController.cs
│   ├── UsuarioController.cs
│   ├── TimeController.cs
│   ├── FilmeController.cs
│   ├── LivroController.cs
│   └── StatusController.cs
├── Models/
│   ├── Produto.cs
│   ├── Aluno.cs
│   ├── Carro.cs
│   ├── Cidade.cs
│   ├── Mensagem.cs
│   ├── Usuario.cs
│   ├── Time.cs
│   ├── Filme.cs
│   ├── Livro.cs
│   └── Status.cs
└── Program.cs
```

---

## Endpoints disponíveis

| Método | Rota        | Retorno                              |
|--------|-------------|--------------------------------------|
| GET    | /produto    | Lista de produtos                    |
| GET    | /aluno      | Lista de alunos                      |
| GET    | /carro      | Lista de carros disponíveis          |
| GET    | /cidade     | Nome da cidade                       |
| GET    | /mensagem   | Mensagem de boas-vindas              |
| GET    | /usuario    | Objeto JSON com nome e idade         |
| GET    | /time       | Lista de times de futebol            |
| GET    | /filme      | Lista de filmes                      |
| GET    | /livro      | Lista de livros                      |
| GET    | /status     | Status da API                        |

---

## Como executar

```bash
dotnet watch run
```

A API ficará disponível em: `http://localhost:5131`

---

## Exemplo de resposta

**GET /usuario**
```json
{
  "nome": "Thiago",
  "idade": 30
}
```

**GET /time**
```json
[
  "Grêmio",
  "Internacional",
  "Juventude"
]
```

---

## Padrão utilizado

Cada funcionalidade segue a separação:

- **Model** → guarda os dados
- **Controller** → recebe a requisição, instancia a Model e retorna com `Ok()`

```csharp
// Model
public class Usuario
{
    public string Nome { get; set; } = "Thiago";
    public int Idade { get; set; } = 30;
}

// Controller
[HttpGet]
public IActionResult Get()
{
    var usuario = new Usuario();
    return Ok(usuario);
}
```

---

## Tecnologias

- .NET 8
- ASP.NET Core Web API
- C#

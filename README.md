Atividade 08/06 - WEB API GET com Models
API REST desenvolvida em .NET 8 com controllers organizados seguindo o padrão MVC, separando os dados (Models) da lógica de rota (Controllers).

Estrutura do Projeto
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

Endpoints disponíveis
MétodoRotaRetornoGET/produtoLista de produtosGET/alunoLista de alunosGET/carroLista de carros disponíveisGET/cidadeNome da cidadeGET/mensagemMensagem de boas-vindasGET/usuarioObjeto JSON com nome e idadeGET/timeLista de times de futebolGET/filmeLista de filmesGET/livroLista de livrosGET/statusStatus da API

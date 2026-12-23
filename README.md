# CadastroLogin-CSharp
 
Mini sistema de cadastro e login pelo terminal, feito em C#. É um projeto de estudo, em evolução.
 
## Funcionalidades
 
- Menu com as opções Cadastrar, Login e Sair
- Cadastro com nome, e-mail, senha e confirmação de senha
- Verificação de e-mail (precisa conter `@` e `.com`)
- Verificação de senha (mínimo de 8 caracteres)
- Login comparando e-mail e senha com os dados cadastrados
 
## Como executar
 
Requisito: [SDK do .NET 10](https://dotnet.microsoft.com/download)
 
```bash
git clone https://github.com/DevGusta08/CadastroLogin-CSharp.git
cd CadastroLogin-CSharp
dotnet run
```
 
## Estrutura
 
```
CadastroLogin-CSharp/
├── Program.cs              # código do sistema
├── CadastroLogin.csproj    # configuração do projeto
└── docs/
    ├── algoritmo.md        # algoritmo planejado
    └── diagrama.png        # diagrama do fluxo
```
 
Veja o [algoritmo](docs/algoritmo.md) e o [diagrama](docs/diagrama.png).
 
## Próximas melhorias
 
- [ ] Melhorar a aparência no terminal
- [ ] Avisar quando a opção do menu for inválida
- [ ] Bloquear o login quando não houver cadastro
- [ ] Exigir o e-mail correto no login
- [ ] Repetir a pergunta até o e-mail e a senha serem válidos
- [ ] Salvar os dados em arquivo

## Autor
 
Gustavo Gabriel Miranda: [GitHub](https://github.com/DevGusta08) · [LinkedIn](https://www.linkedin.com/in/gustavo-gabriel-miranda-4998b3446)
using System;
using System.Reflection;

class Program
{
    static void Main()
    {
        Console.WriteLine("\n>> Mini sistema de cadastro e login <<");
        string opcao;
        string email =  "";
        string senha =  "";
        do
        {
            Console.WriteLine("\nMenu: ");
            Console.WriteLine("1. Cadastrar\n2. Login\n3. Sair");
            Console.Write("Digite sua opção: ");
            opcao = Console.ReadLine() ?? "";
        
            switch (opcao)
            {
                case "1":
                    Console.WriteLine("\n> Bem-vindo ao cadastro! <");
                    Console.Write("Digite seu nome completo: ");
                    string nomeCompleto = Console.ReadLine() ?? "";
                    Console.WriteLine("Nome registrado!");
                    Console.Write("\nDigite seu e-mail: ");
                    string emailCadastro = Console.ReadLine() ?? "";
                    bool validacaoEmail = emailCadastro.Contains("@") && emailCadastro.Contains(".com");
                    while (validacaoEmail != true)
                    {
                        Console.WriteLine("Seu e-email está inválido.");
                        Console.Write("\nDigite novamente: ");
                        emailCadastro = Console.ReadLine() ?? "";
                        break;
                    }
                    Console.WriteLine("E-mail válido e registrado.");
                    Console.Write("\nDigite uma senha: ");
                    string senhaCadastro = Console.ReadLine() ?? "";
                    while (senhaCadastro.Length < 8)
                    {
                        Console.WriteLine("Senha com poucos caracteres (mínimo 8).");
                        Console.Write("\nDigite novamente: ");
                        senhaCadastro = Console.ReadLine() ?? "";
                        break;
                    }
                    Console.Write("\nConfirme sua senha: ");
                    string confirmadaSenha = Console.ReadLine() ?? "";
                    while (confirmadaSenha != senhaCadastro)
                    {
                        Console.WriteLine("Senha errada.");
                        Console.Write("\nDigite novamente: ");
                        confirmadaSenha = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine("senha registrada.");
                    Console.WriteLine("\n> Seu cadastro está feito! <");
                    email = emailCadastro;
                    senha = senhaCadastro;
                    Console.Write("\nPressione 'Enter' para voltar ao menu...");
                    string btMenu = Console.ReadLine() ?? "";
                    if (btMenu == "") {}
                    break;
                case "2":
                    Console.WriteLine("\n> Bem-vindo ao Login! <");
                    Console.Write("Digite seu e-mail: ");
                    string emailLogin = Console.ReadLine() ?? "";
                    bool validacaoEmailLogin = emailLogin.Contains("@") && emailLogin.Contains(".com");
                    while (validacaoEmailLogin != true)
                    {
                        Console.WriteLine("Seu e-email está inválido.");
                        Console.Write("Digite novamente: ");
                        emailLogin = Console.ReadLine() ?? "";
                        break;
                    }
                    while (emailLogin != email)
                    {
                        Console.WriteLine("Seu e-email está incorreto.");
                        Console.Write("\nDigite novamente: ");
                        emailLogin = Console.ReadLine() ?? "";
                        break;
                    }
                    Console.WriteLine("E-mail registrado com sucesso.");
                    Console.Write("\nDigite sua senha: ");
                    string senhaLogin = Console.ReadLine() ?? "";
                    while (senhaLogin.Length < 8)
                    {
                        Console.WriteLine("Senha com poucos caracteres (mínimo 8).");
                        Console.Write("\nDigite novamente: ");
                        senhaLogin = Console.ReadLine() ?? "";
                        break;
                    }
                    while (senhaLogin != senha)
                    {
                        Console.WriteLine("Sua senha está incorreta.");
                        Console.Write("\nDigite novamente: ");
                        senhaLogin = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine("\nLogin feito com sucesso!");
                    Console.Write("\nPressione 'Enter' para voltar ao menu...");
                    btMenu = Console.ReadLine() ?? "";
                    if (btMenu == "") {}
                    break;
                case "3":
                    break;
            }
        } while (opcao != "3");
    }
}
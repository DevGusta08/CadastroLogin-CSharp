using System;
using System.Reflection;

class Program
{
    static void Main()
    {
        string opcao;
        string email =  "";
        string senha =  "";
        do
        {
            Console.WriteLine("mini sistema de cadastro e login");
            Console.WriteLine("1. Cadastrar\n2. Login\n3. Sair");
            Console.Write("Digite sua opção: ");
            opcao = Console.ReadLine() ?? "";
        
            switch (opcao)
            {
                case "1":
                    Console.WriteLine("\nBem-vindo ao cadastro!");
                    Console.Write("Digite seu nome completo:");
                    string nomeCompleto = Console.ReadLine() ?? "";
                    Console.WriteLine("Nome registrado!");
                    Console.Write("Digite seu e-mail: ");
                    string emailCadastro = Console.ReadLine() ?? "";
                    bool validacaoEmail = emailCadastro.Contains("@") && emailCadastro.Contains(".com");
                    while (validacaoEmail != true)
                    {
                        Console.WriteLine("Seu e-email está inválido.");
                        Console.Write("Digite novamente: ");
                        emailCadastro = Console.ReadLine() ?? "";
                        break;
                    }
                    Console.WriteLine("E-mail válido e registrado.");
                    Console.Write("Digite uma senha: ");
                    string senhaCadastro = Console.ReadLine() ?? "";
                    while (senhaCadastro.Length < 8)
                    {
                        Console.WriteLine("Senha com poucos caracteres (mínimo 8).");
                        Console.Write("Digite novamente: ");
                        senhaCadastro = Console.ReadLine() ?? "";
                        break;
                    }
                    Console.Write("Confirme sua senha: ");
                    string confirmadaSenha = Console.ReadLine() ?? "";
                    while (confirmadaSenha != senhaCadastro)
                    {
                        Console.WriteLine("Senha errada.");
                        Console.Write("Digite novamente: ");
                        confirmadaSenha = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine("senha registrada.");
                    Console.WriteLine("Seu cadastro está feito!");
                    email = emailCadastro;
                    senha = senhaCadastro;
                    Console.Write("Pressione 'Enter' para voltar ao menu...");
                    string btMenu = Console.ReadLine() ?? "";
                    if (btMenu == "") {}
                    break;
                case "2":
                    Console.WriteLine("Bem-vindo ao Login!");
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
                        Console.Write("Digite novamente: ");
                        emailLogin = Console.ReadLine() ?? "";
                        break;
                    }
                    Console.Write("Pressione 'Enter' para voltar ao menu...");
                    btMenu = Console.ReadLine() ?? "";
                    if (btMenu == "") {}
                    break;
                case "3":

                    break;
            }
        } while (opcao != "3");
    }
}
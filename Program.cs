using System;
using System.Reflection;

class Program
{
    static void Main()
    {
        Console.WriteLine("mini sistema de cadastro e login");
        Console.WriteLine("1. Cadastrar\n2. Login\n3. Sair");
        Console.Write("Digite sua opção: ");
        string opcao = Console.ReadLine() ?? "";
        bool offOn = true;
        do
        {
            switch (opcao)
            {
                case "1":
                    Console.WriteLine("\nBem-vindo ao cadastro!");
                    Console.Write("Digite seu nome completo:");
                    string nomeCompleto = Console.ReadLine() ?? "";
                    Console.WriteLine("Nome registrado!");
                    Console.Write("Digite seu e-mail: ");
                    string email = Console.ReadLine() ?? "";
                    bool validacaoEmail = email.Contains("@") && email.Contains(".com");
                    while (validacaoEmail != true)
                    {
                        Console.WriteLine("Seu e-email está inválido.");
                        Console.Write("Digite novamente: ");
                        email = Console.ReadLine() ?? "";
                        break;
                    }
                    Console.WriteLine("E-mail válido e registrado.");

                    break;
                case "2":

                    break;
                case "3":

                    break;
            }
            offOn = false;
        } while (offOn == true);
    }
}
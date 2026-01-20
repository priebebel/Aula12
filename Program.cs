using System;

namespace RDI_AULA12
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite a idade: ");
            int idade = int.Parse(Console.ReadLine()!);

            if (Validador.EhMaiorDeIdade(idade))
                Console.WriteLine("Maior de idade");
            else
                Console.WriteLine("Menor de idade");

            Console.Write("Digite o email: ");
            string email = Console.ReadLine()!;

            if (Validador.EmailValido(email))
                Console.WriteLine("Email válido");
            else
                Console.WriteLine("Email inválido");
        }
    }
}
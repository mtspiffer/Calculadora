using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("== CALCULADORA ==");
            Console.WriteLine("Escolha uma operaçao:");
            Console.WriteLine("1- SOMA");
            Console.WriteLine("2- SUBTRAÇÃO");
            Console.WriteLine("3- MULTIPLICAÇÃO");
            Console.WriteLine("4- DIVISÃO");
            Console.WriteLine("0- SAIR");
            Console.Write("OPÇÃO: ");
            string opcao = Console.ReadLine();

            if (opcao == "0")
            {
                Console.WriteLine("Encerrando o programa...");
                break;
            }

            Console.WriteLine($"Você escolheu a opção: {opcao}");

            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}
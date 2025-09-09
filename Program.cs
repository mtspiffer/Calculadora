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
            Console.WriteLine("0-SAIR");
            Console.Write("OPÇÃO: ");
            string opcao = Console.ReadLine();

            if (opcao == "0")
            {
                Console.WriteLine("Encerrando o programa...");
                break;
            }

            if (opcao != "1" && opcao != "2" && opcao != "3" && opcao != "4")
            {
                Console.WriteLine("Opção inválida! Pressione qualquer tecla para tentar novamente...");
                Console.ReadKey();
                continue;
            }

            Console.WriteLine($"Você escolheu a opção: {opcao}");

            // Pedir os dois números
            double num1 = LerNumero("Digite o primeiro número: ");

            double num2 = LerNumero("Digite o segundo número: ");

            double resultado = 0;
            bool operacaoValida = true;

            switch (opcao)
            {
                case "1":
                    resultado = num1 + num2;
                    break;
                case "2":
                    resultado = num1 - num2;
                    break;
                case "3":
                    resultado = num1 * num2;
                    break;
                case "4":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Erro: Divisão por zero!");
                    }
                    else
                    {
                        resultado = num1 / num2;
                    }
                    break;
            }

            if (operacaoValida)
            {
                Console.WriteLine($"Resultado: {resultado}");
            }


            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }

    //Metodo par ler e validar números
    static double LerNumero(string mensagem)
    {
        double numero;
        while (true)
        {
            Console.Write(mensagem);
            if (double.TryParse(Console.ReadLine(), out numero))
            {
                return numero;
            }
            Console.WriteLine("Entrada inválida. Por favor, Digite um número válido.");
        } 
    }   
}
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

            switch (opcao)
            {
                case "1":
                    resultado = Somar(num1, num2);
                    break;
                case "2":
                    resultado = Subtrair(num1, num2);
                    break;
                case "3":
                    resultado = Multiplicar(num1, num2);
                    break;
                case "4":
                    resultado = Dividir(num1, num2);
                    break;   
            }

            // Mostra o resultado só se ele for numero valido
            if (!double.IsNaN(resultado))
            {
                Console.WriteLine($"Resultado: {resultado}");
            }


            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }

    static double Somar(double a, double b)
    {
        return a + b;
    }

    static double Subtrair(double a, double b)
    {
        return a - b;
    }

    static double Multiplicar(double a, double b)
    {
        return a * b;
    }

    static double Dividir(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Erro: Divisão por zero!");
            return double.NaN;
        }
        return a / b;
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
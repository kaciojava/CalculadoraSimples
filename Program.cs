using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=====CALCULADORA SIMPLES=====");
        Console.Write("Escoha um numero: ");
        double num1 = double.Parse(Console.ReadLine());

        Console.Write("Escoha uma operacao (+, -, *, /): ");
        string operacao = Console.ReadLine();

        Console.Write("Escoha outro numero: ");
        double num2 = double.Parse(Console.ReadLine());
        switch (operacao)
        {
            case "+":
                Console.WriteLine("Resultado: " + (num1 + num2));
                break;
            case "-":
                Console.WriteLine("Resultado: " + (num1 - num2));
                break;
            case "*":
                Console.WriteLine("Resultado: " + (num1 * num2));
                break;
            case "/":
                if (num2 != 0)
                    Console.WriteLine("Resultado: " + (num1 / num2));
                else
                    Console.WriteLine("Erro: Divisão por zero.");
                break;
            default:
                Console.WriteLine("Operação inválida.");
                return;
        }
        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}
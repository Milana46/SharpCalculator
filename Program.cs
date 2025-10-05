using System;
using sharpcalc;

namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Введите первое число: ");
                string firstString = Console.ReadLine();
                if (!double.TryParse(firstString, out double firstNumber))
                {
                    Console.WriteLine("Введите число");
                    continue;
                }

                Console.Write("Выберете операцию (+, -, *, /): ");
                string operation = Console.ReadLine();

                Console.Write("Введите второе число: ");
                string secondString = Console.ReadLine();
                if (!double.TryParse(secondString, out double secondNumber))
                {
                    Console.WriteLine("Введите число");
                    continue;
                }
                try
                {
                    double result = AllOperations(firstNumber, operation, secondNumber);
                    Console.WriteLine($"Результат: {firstNumber} {operation} {secondNumber} = {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }

                Console.Write("Нужна новая операция? (y/n): ");
                if (Console.ReadLine()?.ToLower() != "y") break;
                Console.WriteLine();
            }
            
            Console.WriteLine("До новых встреч!");
        }

        static double AllOperations(double a, string o, double b)
        {
            switch (o)
            {
                case "+":
                    return Calculator.Plus(a, b);
                case "-":
                    return Calculator.Minus(a, b);
                case "*":
                    return Calculator.Umn(a, b);
                case "/":
                    return Calculator.Devide(a, b);
                default:
                    throw new ArgumentException($"Неизвестная операция: {o}");
            }
        }
    }
}
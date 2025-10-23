using System;
using System.Globalization;

namespace calculator
{
    class Program
    {
        static void Main()
        {
            CultureInfo culture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
            culture.NumberFormat.NumberDecimalSeparator = ".";

            Console.WriteLine("=== КАЛЬКУЛЯТОР ==="); 

            while (true)
            {
                float num1 = GetNumber("Введите первое значение: ");
                float num2 = GetNumber("Введите второе значение: "); 
                
                string choice = ShowMenu();
                Calculators(num1, num2, choice);
                
                if (!AskContinue()) 
                {
                    Console.WriteLine("Программа завершена!"); 
                    return; 
                }

                Console.WriteLine(new string('=', 30)); 
            }
        }

        static float GetNumber(string prompt)
        {
            while (true) 
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                
                try
                {
                    return float.Parse(input.Replace(',', '.'), CultureInfo.InvariantCulture);
                }
                catch
                {
                    Console.WriteLine("Ошибка! Введите корректное число."); 
                }
            }
        }

        static string ShowMenu()
        {
            Console.WriteLine("\nВыберите операцию: "); 
            Console.WriteLine("1 - Сложение (+)");
            Console.WriteLine("2 - Вычитание (-)");
            Console.WriteLine("3 - Умножение (*)");
            Console.WriteLine("4 - Деление (/)");
            Console.WriteLine("5 - Остаток от деления (%)"); 
            
            Console.Write("Ваш выбор: "); 
            return Console.ReadLine();
        }

        static void Calculators(float num1, float num2, string choice)
        {
            switch (choice)
            {
                case "1": Console.WriteLine($"Результат: {num1} + {num2} = {num1 + num2}"); break;
                case "2": Console.WriteLine($"Результат: {num1} - {num2} = {num1 - num2}"); break;
                case "3": Console.WriteLine($"Результат: {num1} * {num2} = {num1 * num2}"); break;
                case "4":
                    if (num2 == 0) Console.WriteLine("Ошибка: деление на ноль");
                    else Console.WriteLine($"Результат: {num1} / {num2} = {num1 / num2}");
                    break;
                case "5": 
                    if (num2 == 0) Console.WriteLine("Ошибка: деление на ноль");
                    else Console.WriteLine($"Результат: {num1} % {num2} = {num1 % num2}");
                    break;
                default: Console.WriteLine("Неверный выбор операции!"); break;
            }
        }
        
        static bool AskContinue()
        { 
            Console.WriteLine("\nПродолжить или закончить?");
            Console.WriteLine("1 - Продолжить");
            Console.WriteLine("2 - Закончить");
            Console.Write("Ваш выбор: "); 
            
            string answer = Console.ReadLine();
            if (answer == "2") return false;
            if (answer != "1") Console.WriteLine("Неверный выбор, продолжаем...");
            return true;
        }
    }
}
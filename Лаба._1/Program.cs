using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.Write("Введите первое целое число: ");
                int a = int.Parse(Console.ReadLine());

                Console.Write("Введите второе целое число: ");
                int b = int.Parse(Console.ReadLine());

                List<string> history = new List<string>();

                while (true)
                {
                    Console.WriteLine("\nМеню операций:");
                    Console.WriteLine("1. Сложение");
                    Console.WriteLine("2. Вычитание");
                    Console.WriteLine("3. Умножение");
                    Console.WriteLine("4. Деление");
                    Console.WriteLine("5. Выход");

                    Console.Write("Выберите номер операции (1-5): ");
                    string choice = Console.ReadLine();

                    if (choice == "5")
                    {
                        Console.WriteLine("Выход из программы.");
                        break;
                    }

                    int result = 0;
                    string operationStr = "";

                    switch (choice)
                    {
                        case "1":
                            result = a + b;
                            operationStr = $"{a} + {b} = {result}";
                            break;
                        case "2":
                            result = a - b;
                            operationStr = $"{a} - {b} = {result}";
                            break;
                        case "3":
                            result = a * b;
                            operationStr = $"{a} * {b} = {result}";
                            break;
                        case "4":
                            if (b == 0)
                            {
                                Console.WriteLine("Ошибка: деление на ноль невозможно!");
                                continue;
                            }
                            result = a / b;
                            operationStr = $"{a} / {b} = {result}";
                            break;
                        default:
                            Console.WriteLine("Некорректный выбор, попробуйте снова.");
                            continue;
                    }

                    Console.WriteLine($"Результат: {result}");

                    history.Add(operationStr);
                    if (history.Count > 5)
                    {
                        history.RemoveAt(0);
                    }

                    Console.WriteLine("\nИстория последних операций:");
                    foreach (var h in history)
                    {
                        Console.WriteLine(h);
                    }
                }
            }
        }
    }
}

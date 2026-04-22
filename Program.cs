
using System;

namespace LabTask11_Console
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Лабораторная работа 3 - Задание 11 (Консоль)";
            Console.WriteLine("=== Вычисление выражения: (3 * x + 2 * y) / 7 ===\n");

            double x, y;

            // Ввод значения x
            Console.Write("Введите значение x: ");
            string inputX = Console.ReadLine();
            if (!double.TryParse(inputX, out x))
            {
                Console.WriteLine("❌ Ошибка: введено некорректное число для x.");
                return;
            }

            // Ввод значения y
            Console.Write("Введите значение y: ");
            string inputY = Console.ReadLine();
            if (!double.TryParse(inputY, out y))
            {
                Console.WriteLine("❌ Ошибка: введено некорректное число для y.");
                return;
            }

            // Вычисление результата
            // Деление на 7.0 гарантирует вещественный результат
            double result = (3 * x + 2 * y) / 7.0;

            // Вывод результата
            Console.WriteLine("\n✅ Результат вычисления: {0:F4}", result);
            Console.WriteLine("Нажмите любую клавишу для завершения...");
            Console.ReadKey();
        }
    }
}


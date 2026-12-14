using System;
using System.Text;

namespace ServiceCenter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Сервісний центр ===");
                Console.WriteLine("1. Довідка");
                Console.WriteLine("2. Таблиця вартості ремонту");
                Console.WriteLine("3. Таблиця завантаження по днях і категоріях");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowCostTable();
                        Pause();
                        break;
                    case "3":
                        ShowWorkloadTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема: Сервісний центр");
            Console.WriteLine("Головна сутність: Заявка на ремонт");
            Console.WriteLine("Поля сутності та їхні типи:");
            Console.WriteLine("  - Id: int");
            Console.WriteLine("  - ClientName: string");
            Console.WriteLine("  - DeviceModel: string");
            Console.WriteLine("  - Category: string");
            Console.WriteLine("  - Hours: double");
            Console.WriteLine("  - PartsCost: double");
            Console.WriteLine("  - IsCompleted: bool");
        }

        static void ShowCostTable()
        {
            double from = 0.5;
            double to = 4.0;
            double step = 0.5;
            double hourlyRate = 600.0;
            double baseFee = 250.0;

            Console.WriteLine($"{"Години",10} {"Вартість, грн",16}");
            for (double hours = from; hours <= to + 1e-9; hours += step)
            {
                double totalCost = baseFee + hours * hourlyRate;
                Console.WriteLine($"{hours,10:F2} {totalCost,16:F2}");
            }
        }

        static void ShowWorkloadTable()
        {
            Console.Write("Введіть кількість рядків (категорій): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків має бути додатним цілим числом.");
                return;
            }

            Console.Write("Введіть кількість стовпців (днів/змін): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість стовпців має бути додатним цілим числом.");
                return;
            }

            Console.WriteLine();
            Console.Write($"{"Кат\\День",12}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{$"День {c}",10}");
            }
            Console.WriteLine($"{"Разом",10}");

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            for (int r = 1; r <= rows; r++)
            {
                Console.Write($"{$"Кат. {r}",12}");
                int rowTotal = 0;

                for (int c = 1; c <= cols; c++)
                {
                    int value = r * 2 + c;
                    rowTotal += value;
                    colTotals[c - 1] += value;
                    grandTotal += value;
                    Console.Write($"{value,10}");
                }

                Console.WriteLine($"{rowTotal,10}");
            }

            Console.Write($"{"Разом",12}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colTotals[c],10}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }
    }
}


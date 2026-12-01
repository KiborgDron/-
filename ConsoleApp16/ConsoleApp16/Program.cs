using System;
using System.Globalization;

namespace Lab8_KvitkovyiMagazyn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            string[] codes = new string[0];
            string[] names = new string[0];
            int[] speciesCodes = new int[0];
            double[] heights = new double[0];
            double[] prices = new double[0];
            int[] quantities = new int[0];
            string[] arrivalDates = new string[0];
            string[] wateringModes = new string[0];

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? string.Empty;
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowNotImplemented("Показ усіх позицій"); Pause(); break;
                    case "2": ShowNotImplemented("Додавання нової позиції"); Pause(); break;
                    case "3": ShowNotImplemented("Пошук позиції"); Pause(); break;
                    case "4": ShowNotImplemented("Зміна позиції"); Pause(); break;
                    case "5": ShowNotImplemented("Видалення позиції"); Pause(); break;
                    case "6": ShowReportTable(codes, names, speciesCodes, heights, prices, quantities, arrivalDates, wateringModes); Pause(); break;
                    case "7": ShowNotImplemented("Збереження у файл"); Pause(); break;
                    case "8": ShowNotImplemented("Завантаження з файлу"); Pause(); break;
                    case "9": ShowNotImplemented("Експорт у CSV"); Pause(); break;
                    case "10": ShowAbout(); RunTabulationDemo(); Pause(); break;
                    case "0": running = false; break;
                    default: ShowError("Введіть число від 0 до 10."); Pause(); break;
                }
            }

            Console.WriteLine("Програму завершено. До побачення!");
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("======================================");
            Console.WriteLine("          КВІТКОВИЙ МАГАЗИН");
            Console.WriteLine("======================================");
            Console.WriteLine("1 — Показати всі позиції");
            Console.WriteLine("2 — Додати нову позицію");
            Console.WriteLine("3 — Знайти позицію");
            Console.WriteLine("4 — Змінити позицію");
            Console.WriteLine("5 — Видалити позицію");
            Console.WriteLine("6 — Звітна таблиця");
            Console.WriteLine("7 — Зберегти у файл");
            Console.WriteLine("8 — Завантажити з файлу");
            Console.WriteLine("9 — Експорт у CSV");
            Console.WriteLine("10 — Довідник видів рослин і табулювання");
            Console.WriteLine("0 — Вихід");
            Console.WriteLine("======================================");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
        }

        static void ShowError(string message)
        {
            Console.WriteLine($"Помилка! {message}");
        }

        static void ShowNotImplemented(string featureName)
        {
            Console.WriteLine($"{featureName} поки не реалізовано.");
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== ПРО ПРОЄКТ: КВІТКОВИЙ МАГАЗИН ===");
            Console.WriteLine("Сутність: позиція рослини в каталозі магазину.");
            Console.WriteLine("Поля сутності та їх типи:");
            Console.WriteLine("  - Код (string)");
            Console.WriteLine("  - Назва рослини (string)");
            Console.WriteLine("  - Код виду (int)");
            Console.WriteLine("  - Висота (double)");
            Console.WriteLine("  - Ціна (double)");
            Console.WriteLine("  - Кількість (int)");
            Console.WriteLine("  - Дата завозу (string)");
            Console.WriteLine("  - Полив (string)");
            Console.WriteLine();
        }

        static double CalculatePositionValue(double price, int quantity, double discountPercent)
        {
            if (price < 0 || quantity < 0)
            {
                return 0.0;
            }

            double gross = price * quantity;
            return gross * (1.0 - discountPercent / 100.0);
        }

        static void TabulateFunction(double start, double end, double step)
        {
            if (step <= 0)
            {
                ShowError("Крок має бути більшим за 0.");
                return;
            }

            if (start > end)
            {
                ShowError("Початок інтервалу не може перевищувати кінець.");
                return;
            }

            Console.WriteLine("=== ТАБУЛЮВАННЯ ФУНКЦІЇ y = (x / 7) * 100 ===");
            Console.WriteLine("     x      |      y");
            Console.WriteLine("------------+------------");

            for (double x = start; x <= end + step * 1e-9; x += step)
            {
                double y = (x / 7.0) * 100.0;
                Console.WriteLine($"{x,10:F2} | {y,10:F2}");
            }

            double sampleValue = CalculatePositionValue(120.0, 3, 10.0);
            Console.WriteLine();
            Console.WriteLine($"Приклад розрахунку вартості партії (120 грн x 3 шт, знижка 10%): {sampleValue:F2} грн");
        }

        static void RunTabulationDemo()
        {
            double start = ReadDouble("Введіть початок інтервалу x: ", -1000.0, 1000.0);
            double end = ReadDouble("Введіть кінець інтервалу x: ", start, 1000.0);
            double step = ReadDouble("Введіть крок табулювання: ", 0.01, 1000.0);
            Console.WriteLine();
            TabulateFunction(start, end, step);
        }

        static void ShowReportTable(
            string[] codes,
            string[] names,
            int[] speciesCodes,
            double[] heights,
            double[] prices,
            int[] quantities,
            string[] arrivalDates,
            string[] wateringModes)
        {
            Console.WriteLine("ЗВІТНА ТАБЛИЦЯ КВІТКОВОГО МАГАЗИНУ");
            Console.WriteLine();

            for (int row = 0; row < 2; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    Console.Write("+----------------");
                }

                Console.WriteLine("+");

                if (row == 0)
                {
                    Console.WriteLine(
                        "| Код            | Назва рослини  | Код виду       | Висота         | Ціна           | Кількість      | Дата завозу    | Полив          |");
                }
            }

            Console.WriteLine();

            if (codes.Length == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            for (int i = 0; i < codes.Length; i++)
            {
                double totalRowValue = CalculatePositionValue(prices[i], quantities[i], 0.0);
                Console.WriteLine(
                    $"| {codes[i],-14} | {names[i],-14} | {speciesCodes[i],-14} | {heights[i],-14:F2} | {prices[i],-14:F2} | {quantities[i],-14} | {arrivalDates[i],-14} | {wateringModes[i],-14} | Сума: {totalRowValue:F2}");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine();

                if (!int.TryParse(raw, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(raw))
                {
                    Console.WriteLine("Помилка: введіть дійсне число.");
                    continue;
                }

                string normalized = raw.Trim().Replace(',', '.');
                if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) || double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: введіть коректне число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }
    }
}
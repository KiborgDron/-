
Console.OutputEncoding = System.Text.Encoding.UTF8;

int choice = -1;

while (choice != 0)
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
    Console.WriteLine("10 — Довідник видів рослин");
    Console.WriteLine("0 — Вихід");
    Console.WriteLine("======================================");

    Console.Write("Ваш вибір: ");

    string? input = Console.ReadLine();

    if (!int.TryParse(input, out choice))
    {
        choice = -1;
    }

    Console.WriteLine();

    switch (choice)
    {
        case 1:
            Console.WriteLine("Показ позицій поки не реалізовано.");
            break;

        case 2:
            Console.WriteLine("Додавання позицій поки не реалізовано.");
            break;

        case 3:
            Console.WriteLine("Пошук позицій поки не реалізовано.");
            break;

        case 4:
            Console.WriteLine("Зміна позицій поки не реалізована.");
            break;

        case 5:
            Console.WriteLine("Видалення позицій поки не реалізовано.");
            break;

        case 6:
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
            Console.WriteLine("Записів поки немає.");
            break;

        case 7:
            Console.WriteLine("Збереження у файл поки не реалізовано.");
            break;

        case 8:
            Console.WriteLine("Завантаження з файлу поки не реалізовано.");
            break;

        case 9:
            Console.WriteLine("Експорт у CSV поки не реалізовано.");
            break;

        case 10:
            Console.WriteLine("Довідник видів рослин поки не реалізовано.");
            break;

        case 0:
            Console.WriteLine("Програму завершено. До побачення!");
            break;

        default:
            Console.WriteLine("Помилка! Введіть число від 0 до 10.");
            break;
    }

    if (choice != 0)
    {
        Console.WriteLine();
        Console.WriteLine("Натисніть будь-яку клавішу для продовження...");
        Console.ReadKey(true);
    }
}


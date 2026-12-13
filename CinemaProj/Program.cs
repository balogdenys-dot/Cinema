using System;
using System.IO;
using System.Text;
using System.Globalization;
namespace Program;

internal class Program
{
    const int Capacity = 100;
    const int CatCapacity = 20;

    const int UserCapacity = 50;
    const string RoleAdmin = "адміністратор";
    const string RoleUser = "користувач";
    static bool UnsavedChange = false;

    static int[] userIds = new int[UserCapacity];
    static string[] logins = new string[UserCapacity];
    static int[] hashes = new int[UserCapacity];
    static string[] fullNames = new string[UserCapacity];
    static string[] roles = new string[UserCapacity];
    static bool[] userActive = new bool[UserCapacity];
    static int userCount = 0;
    static int nextUserId = 1;
    static int currentUser = -1;

    const string CsvSeparator = ";";

    static int[] sessionIds = new int[Capacity];
    static string[] movieTitles = new string[Capacity];
    static int[] hallIds = new int[Capacity];
    static DateTime[] sessionDates = new DateTime[Capacity];
    static double[] ticketPrices = new double[Capacity];
    static int[] soldSeats = new int[Capacity];
    static int[] totalSeats = new int[Capacity];

    static int count = 0;
    static int nextId = 1;

    static int[] hallCatIds = new int[CatCapacity];
    static string[] hallCatNames = new string[CatCapacity];
    static bool[] hallCatActive = new bool[CatCapacity];
    static int hallCatCount = 0;
    static int nextHallCatId = 1;

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.WriteLine($"Папка даних: {AppContext.BaseDirectory}");
        LoadAll();
        CreateFirstAdmin();

        bool appRunning = true;
        while (appRunning)
        {
            Console.WriteLine("=== Кінотеатр: вхід ===");
            Console.WriteLine("1 - Увійти");
            Console.WriteLine("2 - Зареєструватися");
            Console.WriteLine("0 - Вихід з програми");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    int index = Login();
                    if (index >= 0)
                    {
                        currentUser = index;
                        Console.WriteLine($"Вітаємо {fullNames[index]}. Роль: {roles[index]}.");
                        Pause();
                        RunMenu();
                        currentUser = -1;
                    }
                    else
                    {
                        Pause();
                    }
                    break;
                case "2":
                    Register();
                    Pause();
                    break;
                case "0":
                    SaveBeforeExit();
                    appRunning = false;
                    Console.WriteLine("До побачення");
                    break;
                default:
                    Console.WriteLine("Немає такого пункту. Спробуйте ще раз");
                    Pause();
                    break;
            }
        }
    }

    static void RunMenu()
    {
        if (currentUser < 0)
        {
            Console.WriteLine("Спочатку увійдіть у систему.");
            return;
        }

        double[] values = new double[100];
        int valuesCount = 0;

        bool running = true;
        while (running)
        {
            bool admin = IsAdmin();
            Console.WriteLine($"=== Кінотеатр === [{logins[currentUser]}, {roles[currentUser]}]");
            Console.WriteLine("1 - Про програму");
            Console.WriteLine("2 - Таблиця вартості квитків");
            Console.WriteLine("3 - Показати всі сеанси");
            if (admin)
            {
                Console.WriteLine("4 - Додати сеанс");
                Console.WriteLine("5 - Заповнити тестовими сеансами (5 записів)");
                Console.WriteLine("6 - Видалити сеанс");
            }
            Console.WriteLine("7 - Підсумки - заповненість % та касовий збір");
            Console.WriteLine("8 - Пошук за частиною назви фільму");
            Console.WriteLine("9 - Пошук за діапазоном ціни квитка");
            Console.WriteLine("10 - Пошук кілька сеансів");
            if (admin)
            {
                Console.WriteLine("11 - Змінити запис за номером");
                Console.WriteLine("12 - Довідник залів - переглянути");
                Console.WriteLine("13 - Довідник залів - додати категорію");
                Console.WriteLine("14 - Довідник залів - увімкнути/вимкнути");
            }
            Console.WriteLine("15 - Зведена таблиця");
            Console.WriteLine("16 - Дослід: коди символів і байти UTF-8");
            Console.WriteLine("17 - Дослід: відбиток пароля");
            Console.WriteLine("18 - Змінити пароль");
            if (admin)
            {
                Console.WriteLine("19 - Зберегти дані у файли");
                Console.WriteLine("20 - Завантажити дані з файлів");
            }
            if (admin)
            {
                Console.WriteLine("21 - Експорт сеансів у CSV");
                Console.WriteLine("22 - Імпорт сеансів із CSV");
            }
            Console.WriteLine("0 - Вийти з акаунта");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1": ShowAbout(); Pause(); break;
                case "2": ShowCostTable(); Pause(); break;
                case "3": PrintSessionsTable(); Pause(); break;
                case "4": AddSession(); Pause(); break;
                case "5": AutoSessions(); Pause(); break;
                case "6": DeleteSession(); Pause(); break;
                case "7": PrintSessionTotals(); Pause(); break;
                case "8": SearchByTitle(); Pause(); break;
                case "9": SearchByPrice(); Pause(); break;
                case "10": SearchSessionsMulti(); Pause(); break;
                case "11": EditSession(); Pause(); break;
                case "12": PrintHallsCats(); Pause(); break;
                case "13": AddHallCategory(); Pause(); break;
                case "14": TurnONOFF(); Pause(); break;
                case "15": int mode = ReadInt("Режим (1 - кількість сеансів, 2 - касовий збір): "); if (mode == 1 || mode == 2) { SummaryMH(mode); } else { Console.WriteLine("Некоректний режим."); } Pause(); break;
                case "16": CharCodes(); Pause(); break;
                case "17": Hash(); Pause(); break;
                case "18": ChangePassword(); Pause(); break;
                case "19": if (RequireAdmin()) { SaveAll(); } Pause(); break;
                case "20": if (RequireAdmin()) { LoadAll(); } Pause(); break;
                case "21": ExportSessionsCsv(); Pause(); break;
                case "22": ImportSessionsCsv(); Pause(); break;
                case "0": SaveBeforeExit(); running = false; Console.WriteLine("Ви вийшли з акаунта."); Pause(); break;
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
        Console.WriteLine("Тема: Кінотеатр");
        Console.WriteLine("Головна сутність: Сеанс");
        Console.WriteLine("Перелік полів та їх типи даних:");
        Console.WriteLine("  - int код сеансу");
        Console.WriteLine("  - string назва фільму");
        Console.WriteLine("  - int код — зал, з довідника");
        Console.WriteLine("  - DateTime дата й час");
        Console.WriteLine("  - double ціна квитка");
        Console.WriteLine("  - int продано місць");
        Console.WriteLine("  - int усього місць");
        Console.WriteLine("  - Підсумкова величина: заповненість залів у відсотках і касовий збір за день");
    }

    static void ShowCostTable()
    {
        Console.WriteLine("---Табуляція вартості---");

        double basePrice = 120;
        Console.WriteLine($"Ціна одного квитка: {basePrice}");
        double start = ReadDouble("Введіть початкову кількість квитків: ");
        double end = ReadDouble("Введіть кінцеву кількість квитків: ");
        double step = ReadDouble("Введіть крок табуляції: ");

        Console.WriteLine($"{"Кількість"} | {"Вартість"}");

        for (double x = start; x <= end; x += step)
        {
            double y = x * basePrice;
            Console.WriteLine($"{x} | {y}");
        }
    }

    static void ShowloadTable(double[] values, ref int count)
    {
        const int maxSeats = 80;
        int totalTickets = 0;

        Console.WriteLine("Таблиця завантаження залів з двома входами та підсумками");

        double ticketPrice = ReadDouble("Введіть ціну квитка: ");
        if (ticketPrice <= 0)
        {
            Console.WriteLine("Некоректне значення ціни");
            return;
        }

        int rows = ReadInt("Введіть кількість залів: ");
        if (rows <= 0)
        {
            Console.WriteLine("Некоректне значення");
            return;
        }

        int cols = ReadInt("Введіть кількість днів показу фільмів: ");
        if (cols <= 0)
        {
            Console.WriteLine("Некоректне значення");
            return;
        }

        Console.WriteLine("\nВведіть кількість проданих квитків, максимум 80 у залі:");

        int[,] soldData = new int[rows, cols];
        int[] rowTotals = new int[rows];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int ticketsSold;
                while (true)
                {
                    ticketsSold = ReadInt($"[Зал {i + 1}, День {j + 1}] квитків (0-{maxSeats}): ");
                    if (ticketsSold >= 0 && ticketsSold <= maxSeats)
                    {
                        break;
                    }
                    Console.WriteLine($"Помилка! Введіть число від 0 до {maxSeats}.");
                }
                soldData[i, j] = ticketsSold;
                rowTotals[i] += ticketsSold;
                totalTickets += ticketsSold;
            }
        }

        double[] revenues = new double[rows];
        for (int i = 0; i < rows; i++)
        {
            revenues[i] = CalculateRevenue(ticketPrice, rowTotals[i]);
        }

        PrintTable(soldData, rowTotals, revenues, rows, cols);

        AddValue(values, ref count, revenues);
        Console.WriteLine($"\nКасові збори залів додано в масив. Значень у масиві: {count}");

        Console.WriteLine();
        ShowStatistics(values, count);
    }

    static double CalculateRevenue(double price, int soldSeats)
    {
        return price * soldSeats;
    }

    static double ReadDouble(string prompt)
    {
        double value = 0;
        while (true)
        {
            Console.WriteLine(prompt);
            if (double.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }
            Console.WriteLine("Помилка, введіть число.");
        }
    }

    static int ReadInt(string prompt)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }
            Console.WriteLine("Помилка! Введіть ціле число.");
        }
    }

    static void AddValue(double[] values, ref int count, double[] newValues)
    {
        if (values == null || newValues == null)
        {
            return;
        }

        for (int i = 0; i < newValues.Length; i++)
        {
            if (count >= values.Length)
            {
                break;
            }

            values[count] = newValues[i];
            count++;
        }
    }

    static void AddValues(double[] values, ref int count)
    {
        int addAmount = ReadInt("Скільки значень додати? ");
        if (addAmount < 0)
        {
            Console.WriteLine("Кількість не може бути від'ємною.");
            return;
        }

        if (count + addAmount > values.Length)
        {
            Console.WriteLine($"Недостатньо місця в масиві. Вільно: {values.Length - count} значення");
            return;
        }

        double[] input = new double[addAmount];
        for (int i = 0; i < addAmount; i++)
        {
            input[i] = ReadDouble($"Введіть значення {count + i + 1}: ");
        }

        int beforeCount = count;
        AddValue(values, ref count, input);
        Console.WriteLine($"Лічильник змінився: з {beforeCount} значень => {count} значення");
    }

    static void ChangeInt(int number)
    {
        number = 999;
    }

    static void ChangeValue(double[] values, int index, double newValue)
    {
        values[index] = newValue;
    }

    static void PrintTable(double[] values, int count)
    {
        Console.WriteLine("--- Таблиця значень ---");

        if (count <= 0)
        {
            Console.WriteLine("\t\t(порожньо)");
            return;
        }

        Console.WriteLine("Зал\tЗначення");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"№ {i + 1}\t\t\t{values[i]} грн");
        }
    }

    static bool FindMax(double[] values, int count, out double maxValue, out int maxNumber)
    {
        if (values == null || count <= 0)
        {
            maxValue = 0;
            maxNumber = -1;
            return false;
        }

        maxValue = values[0];
        maxNumber = 1;

        for (int i = 1; i < count; i++)
        {
            if (values[i] > maxValue)
            {
                maxValue = values[i];
                maxNumber = i + 1;
            }
        }

        return true;
    }

    static void ShowStatistics(double[] values, int count)
    {
        PrintTable(values, count);

        if (count <= 0)
        {
            Console.WriteLine("Статистика недоступна: набір значень порожній.");
            return;
        }

        double sum = 0;
        double minValue = values[0];
        for (int i = 0; i < count; i++)
        {
            sum += values[i];
            if (values[i] < minValue)
            {
                minValue = values[i];
            }
        }

        double avg = sum / count;
        Console.WriteLine($"Кількість елементів: {count}");
        Console.WriteLine($"Сума: {sum}");
        Console.WriteLine($"Середнє: {avg}");
        Console.WriteLine($"Найменше значення: {minValue}");

        if (FindMax(values, count, out double maxVal, out int maxNum))
        {
            Console.WriteLine($"Найбільше значення: {maxVal} (номер {maxNum})");
        }
    }

    static void RemoveNumber(double[] values, ref int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Масив порожній.");
            return;
        }

        int number = ReadInt($"Введіть номер елемента для видалення (1-{count}): ");
        RemoveAt(values, ref count, number - 1);
    }

    static void RemoveAt(double[] values, ref int count, int index)
    {
        if (values == null || index < 0 || index >= count)
        {
            Console.WriteLine("Неправильний номер елемента.");
            return;
        }

        for (int i = index; i < count - 1; i++)
        {
            values[i] = values[i + 1];
        }

        values[count - 1] = 0;
        count--;
        Console.WriteLine("Елемент видалено.");
    }

    static void PrintTable(int[,] soldData, int[] rowTotals, double[] revenues, int rows, int cols)
    {
        Console.WriteLine("\n--- Таблиця ---");
        Console.Write("Зал / День\t");
        for (int j = 1; j <= cols; j++)
        {
            Console.Write($"День {j}\t");
        }
        Console.WriteLine("Підсумок");

        for (int i = 0; i < rows; i++)
        {
            Console.Write($"Зал {i + 1}\t\t");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{soldData[i, j]}\t");
            }
            Console.WriteLine($"{rowTotals[i]}\t\t{revenues[i]} грн");
        }
    }

    static void AddSession()
    {
        if (!RequireAdmin()) { return; }

        if (count == Capacity)
        {
            Console.WriteLine("Сховище заповнене, видаліть сеанс");
            return;
        }

        const int maxSeats = 80;

        string title = "";
        int hallId;
        DateTime dateTime;
        double price;
        int capacity;
        int sold;

        int activeCount = 0;
        for (int i = 0; i < hallCatCount; i++)
        {
            if (hallCatActive[i])
            {
                activeCount++;
            }
        }

        if (activeCount == 0)
        {
            Console.WriteLine("Немає активних залів у довіднику");
            return;
        }

        Console.WriteLine("Активні зали:");
        for (int i = 0; i < hallCatCount; i++)
        {
            if (hallCatActive[i])
            {
                Console.WriteLine($"  Код {hallCatIds[i]} — {hallCatNames[i]}");
            }
        }

        while (true)
        {
            Console.Write("Назва фільму: ");
            string rawTitle = Console.ReadLine();
            title = Normalize(rawTitle);
            if (IsValidText(title))
            {
                break;
            }
            Console.WriteLine("Помилка! Введіть назву - мінімум 2 літери і без символів");
        }

        while (true)
        {
            hallId = ReadInt("Введіть код залу зі списку активних: ");
            bool foundActive = false;
            for (int i = 0; i < hallCatCount; i++)
            {
                if (hallCatIds[i] == hallId && hallCatActive[i])
                {
                    foundActive = true;
                    break;
                }
            }
            if (foundActive)
            {
                break;
            }
            Console.WriteLine("Помилка! Оберіть код наявного та активного залу.");
        }

        while (true)
        {
            Console.Write("Дата й час (дд.ММ.рррр ГГ:хх): ");
            string rawDate = Console.ReadLine();
            if (rawDate != null)
            {
                rawDate = rawDate.Trim();
            }
            if (DateTime.TryParse(rawDate, out dateTime))
            {
                break;
            }
            Console.WriteLine("Помилка! Введіть коректну дату й час (наприклад, 29.11.2026 18:30).");
        }

        while (true)
        {
            price = ReadDouble("Введіть ціну квитка: ");
            if (price > 0 && price <= 10000)
            {
                break;
            }
            Console.WriteLine("Помилка! Ціна має бути більшою за 0 і не вищою за 10000.");
        }

        while (true)
        {
            capacity = ReadInt($"Усього місць (1-{maxSeats}): ");
            if (capacity >= 1 && capacity <= maxSeats)
            {
                break;
            }
            Console.WriteLine($"Помилка! Максимум місць у залі — {maxSeats}. Введіть число від 1 до {maxSeats}.");
        }

        while (true)
        {
            sold = ReadInt($"Продано місць (0-{capacity}): ");
            if (sold >= 0 && sold <= capacity)
            {
                break;
            }
            Console.WriteLine($"Помилка! Кількість проданих місць не може бути меншою за 0 або більшою за {capacity}.");
        }

        sessionIds[count] = nextId;
        movieTitles[count] = title;
        hallIds[count] = hallId;
        sessionDates[count] = dateTime;
        ticketPrices[count] = price;
        totalSeats[count] = capacity;
        soldSeats[count] = sold;

        count++;
        nextId++;
        UnsavedChange = true;
        Console.WriteLine($"Додано сеанс № {sessionIds[count - 1]}.");
    }

    static void PrintSessionsTable()
    {
        if (count == 0)
        {
            Console.WriteLine("Сховище сеансів порожнє.");
            return;
        }

        Console.WriteLine("№  | Код | Назва фільму         | Зал            | Дата й час       | Ціна   | Місця | Заповн.");
        Console.WriteLine("-----------------------------------------------------------------------------------------------");

        for (int i = 0; i < count; i++)
        {
            string title = Fit(movieTitles[i], 20);
            string hallTitle = Fit(HallName(hallIds[i]), 14);

            double fill = 0;
            if (totalSeats[i] > 0)
            {
                fill = Math.Round(soldSeats[i] * 100.0 / totalSeats[i], 1);
            }

            string seats = $"{soldSeats[i]}/{totalSeats[i]}";

            Console.WriteLine($"{(i + 1),-2} | {sessionIds[i],-3} | {title,-20} | {hallTitle,-14} | {sessionDates[i]:dd.MM.yyyy HH:mm} | {ticketPrices[i],-6} | {seats,-5} | {fill}%");
        }

        Console.WriteLine($"\nКількість записів: {count}");
    }

    static void AutoSessions()
    {
        if (!RequireAdmin()) { return; }

        string[] testTitles = { "Залізна Людина", "Заласунки", "Таксі 2", "Бджоляр", "Зелена Книга" };
        int[] testHalls = { 1, 2, 1, 3, 2 };
        DateTime[] testDates =
        {
            new DateTime(2026, 11, 29, 14, 0, 0),
            new DateTime(2026, 11, 29, 17, 0, 0),
            new DateTime(2026, 11, 29, 20, 0, 0),
            new DateTime(2026, 11, 30, 15, 30, 0),
            new DateTime(2026, 11, 30, 18, 45, 0)
                };
        double[] testPrices = { 150.0, 140.0, 180.0, 160.0, 130.0 };
        int[] testTotal = { 80, 80, 75, 70, 80 };
        int[] testSold = { 64, 72, 64, 54, 67 };

        int added = 0;
        for (int i = 0; i < testTitles.Length; i++)
        {
            if (count == Capacity)
            {
                Console.WriteLine($"Сховище заповнене. Додано записів: {added}.");
                return;
            }

            sessionIds[count] = nextId;
            movieTitles[count] = testTitles[i];
            hallIds[count] = testHalls[i];
            sessionDates[count] = testDates[i];
            ticketPrices[count] = testPrices[i];
            totalSeats[count] = testTotal[i];
            soldSeats[count] = testSold[i];

            count++;
            nextId++;
            added++;
        }
        UnsavedChange = true;
        Console.WriteLine($"Додано готових записів: {added}. Усього записів: {count}.");
    }

    static double GetFillPercentage(int[] sold, int[] total, int currentCount)
    {
        if (currentCount <= 0)
        {
            return 0.0;
        }

        int sumSold = 0;
        int sumTotal = 0;
        for (int i = 0; i < currentCount; i++)
        {
            sumSold += sold[i];
            sumTotal += total[i];
        }

        if (sumTotal <= 0)
        {
            return 0.0;
        }
        return Math.Round(sumSold * 100.0 / sumTotal, 1);
    }

    static double GetTotalBox(int[] sold, double[] prices, int currentCount)
    {
        if (currentCount <= 0)
        {
            return 0.0;
        }

        double total = 0.0;
        for (int i = 0; i < currentCount; i++)
        {
            total += sold[i] * prices[i];
        }

        return total;
    }

    static bool CalculateTotals(out double fillPercent, out double boxOffice, out double minPrice, out int minNum, out double maxPrice, out int maxNum, out double avgPrice)
    {
        if (count <= 0)
        {
            fillPercent = 0;
            boxOffice = 0;
            minPrice = 0;
            minNum = -1;
            maxPrice = 0;
            maxNum = -1;
            avgPrice = 0;
            return false;
        }

        int sumSold = 0;
        int sumTotal = 0;
        boxOffice = 0;

        double sumPrices = 0;
        minPrice = ticketPrices[0];
        minNum = 1;
        maxPrice = ticketPrices[0];
        maxNum = 1;

        for (int i = 0; i < count; i++)
        {
            sumSold += soldSeats[i];
            sumTotal += totalSeats[i];
            boxOffice += soldSeats[i] * ticketPrices[i];

            sumPrices += ticketPrices[i];

            if (ticketPrices[i] < minPrice)
            {
                minPrice = ticketPrices[i];
                minNum = i + 1;
            }

            if (ticketPrices[i] > maxPrice)
            {
                maxPrice = ticketPrices[i];
                maxNum = i + 1;
            }
        }

        if (sumTotal > 0)
        {
            fillPercent = Math.Round(sumSold * 100.0 / sumTotal);
        }
        else
        {
            fillPercent = 0.0;
        }

        avgPrice = Math.Round(sumPrices / count);
        return true;
    }

    static void PrintSessionTotals()
    {
        if (!CalculateTotals(out double fillPercent, out double boxOffice, out double minPrice, out int minNum, out double maxPrice, out int maxNum, out double avgPrice))
        {
            Console.WriteLine("Сховище порожнє: підсумкова величина не розрахована.");
            return;
        }

        Console.WriteLine($"Кількість сеансів: {count}");
        Console.WriteLine($"Заповненість залів: {fillPercent}%");
        Console.WriteLine($"Касовий збір: {boxOffice} грн");
        Console.WriteLine($"Найменша ціна квитка: {minPrice} грн (номер запису: {minNum})");
        Console.WriteLine($"Найбільша ціна квитка: {maxPrice} грн (номер запису: {maxNum})");
        Console.WriteLine($"Середня ціна квитка: {avgPrice} грн");
    }

    static void SearchByTitle()
    {
        if (count == 0)
        {
            Console.WriteLine("Пуста таблиця");
            return;
        }

        Console.Write("Введіть частину назви фільму для пошуку: ");
        string findTitle = Console.ReadLine().Trim();
        if (findTitle.Length <= 0)
        {
            Console.WriteLine("Пошук не може бути порожнім");
            return;
        }

        int foundCount = 0;
        for (int i = 0; i < count; i++)
        {
            if (movieTitles[i].ToLower().Contains(findTitle.ToLower()))
            {
                if (foundCount == 0)
                {
                    Console.WriteLine("№  | Код | Назва фільму         | Зал | Дата й час       | Ціна   | Місця | Заповн.");
                    Console.WriteLine("------------------------------------------------------------------------------------");
                }

                double fill = 0;
                if (totalSeats[i] > 0)
                {
                    fill = soldSeats[i] * 100.0 / totalSeats[i];
                }

                string seats = $"{soldSeats[i]}/{totalSeats[i]}";
                string title = movieTitles[i];

                Console.WriteLine($"{(i + 1),-2} | {sessionIds[i],-3} | {title,-20} | {hallIds[i],-3} | {sessionDates[i]:dd.MM.yyyy HH:mm} | {ticketPrices[i],-6} | {seats,-5} | {fill}%");
                foundCount++;
            }
        }
        if (foundCount == 0)
        {
            Console.WriteLine("Нічого не знайдено.");
        }
        else
        {
            Console.WriteLine($"\nЗнайдено записів: {foundCount}");
        }
    }

    static void SearchByPrice()
    {
        if (count == 0)
        {
            Console.WriteLine("Пуста таблиця");
            return;
        }
        double minPrice = ReadDouble("Введіть мінімальну ціну квитка (від): ");
        double maxPrice = ReadDouble("Введіть максимальну ціну квитка (до): ");

        if (minPrice > maxPrice)
        {
            Console.WriteLine("Помилка! Нижня межа не може бути більшою за верхню.");
            return;
        }

        int foundCount = 0;
        for (int i = 0; i < count; i++)
        {
            if (ticketPrices[i] >= minPrice && ticketPrices[i] <= maxPrice)
            {
                if (foundCount == 0)
                {
                    Console.WriteLine("№  | Код | Назва фільму         | Зал | Дата й час       | Ціна   | Місця | Заповн.");
                    Console.WriteLine("------------------------------------------------------------------------------------");
                }

                string title = movieTitles[i];
                double fill = 0;
                if (totalSeats[i] > 0)
                {
                    fill = Math.Round(soldSeats[i] * 100.0 / totalSeats[i], 1);
                }

                string seats = $"{soldSeats[i]}/{totalSeats[i]}";

                Console.WriteLine($"{(i + 1),-2} | {sessionIds[i],-3} | {title,-20} | {hallIds[i],-3} | {sessionDates[i]:dd.MM.yyyy HH:mm} | {ticketPrices[i],-6} | {seats,-5} | {fill}%");
                foundCount++;
            }
        }

        if (foundCount == 0)
        {
            Console.WriteLine("Нічого не знайдено.");
        }
        else
        {
            Console.WriteLine($"Знайдено записів: {foundCount}");
        }
    }

    static void EditSession()
    {
        if (!RequireAdmin()) { return; }

        if (count == 0)
        {
            Console.WriteLine("Пуста таблиця");
            return;
        }

        PrintSessionsTable();
        int number = ReadInt($"\nВведіть номер запису для зміни (1-{count}): ");
        if (number < 1 || number > count)
        {
            Console.WriteLine("Неправильний номер запису");
            return;
        }

        int index = number - 1;
        Console.WriteLine($"Редагування запису № {number} (Код {sessionIds[index]} не редагується). Порожній Enter лишає поле без змін");

        Console.Write($"Назва фільму ({movieTitles[index]}): ");
        string newTitle = Console.ReadLine();
        if (newTitle != null && newTitle != "")
        {
            string normTitle = Normalize(newTitle);
            if (IsValidText(normTitle))
            {
                movieTitles[index] = normTitle;
            }
            else
            {
                Console.WriteLine("Некоректна назва, залишено без змін.");
            }
        }

        Console.Write($"Код залу ({hallIds[index]}): ");
        string newHall = Console.ReadLine();
        if (newHall != null && newHall != "")
        {
            if (int.TryParse(newHall, out int h) && h >= 1 && h <= 10)
            {
                hallIds[index] = h;
            }
            else
            {
                Console.WriteLine("Некоректний код залу, залишено без змін");
            }
        }

        Console.Write($"Дата й час ({sessionDates[index]:dd.MM.yyyy HH:mm}): ");
        string newDate = Console.ReadLine();
        if (newDate != null && newDate != "")
        {
            if (DateTime.TryParseExact(
                newDate.Trim(),
                new[] { "dd.MM.yyyy HH:mm", "dd.MM.yyyy H:mm", "dd.MM.yyyy" },
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime dt))
            {
                sessionDates[index] = dt;
            }
            else
            {
                Console.WriteLine("Некоректна дата, залишено без змін.");
            }
        }

        Console.Write($"Ціна квитка ({ticketPrices[index]}): ");
        string newPrice = Console.ReadLine();
        if (newPrice != null && newPrice != "")
        {
            if (double.TryParse(newPrice, out double p) && p > 0 && p <= 10000)
            {
                ticketPrices[index] = p;
            }
            else
            {
                Console.WriteLine("Некоректна ціна, залишено без змін");
            }
        }

        Console.Write($"Усього місць ({totalSeats[index]}): ");
        string newTotal = Console.ReadLine();
        if (newTotal != null && newTotal != "")
        {
            if (int.TryParse(newTotal, out int t) && t >= 1 && t <= 80)
            {
                totalSeats[index] = t;
            }
            else
            {
                Console.WriteLine("Некоректна кількість місць, залишено без змін");
            }
        }

        Console.Write($"Продано місць ({soldSeats[index]}): ");
        string newSold = Console.ReadLine();
        if (newSold != null && newSold != "")
        {
            if (int.TryParse(newSold, out int s) && s >= 0 && s <= totalSeats[index])
            {
                soldSeats[index] = s;
            }
            else
            {
                Console.WriteLine("Некоректна кількість проданих місць, залишено без змін");
            }
        }
        UnsavedChange = true;
        Console.WriteLine("Запис оновлено");

    }

    static void DeleteSession()
    {
        if (!RequireAdmin()) { return; }

        if (count == 0)
        {
            Console.WriteLine("Пуста таблиця");
            return;
        }

        PrintSessionsTable();
        int number = ReadInt($"\nВведіть номер запису для видалення (1-{count}): ");
        if (number < 1 || number > count)
        {
            Console.WriteLine("Неправильний номер запису.");
            return;
        }

        int index = number - 1;
        Console.Write($"Підтвердити видалення сеансу «{movieTitles[index]}» (так/ні): ");
        string confirm = Console.ReadLine();
        if (confirm == null || confirm.Trim().ToLower() != "так")
        {
            Console.WriteLine("Видалення скасовано.");
            return;
        }

        for (int i = index; i < count - 1; i++)
        {
            sessionIds[i] = sessionIds[i + 1];
            movieTitles[i] = movieTitles[i + 1];
            hallIds[i] = hallIds[i + 1];
            sessionDates[i] = sessionDates[i + 1];
            ticketPrices[i] = ticketPrices[i + 1];
            soldSeats[i] = soldSeats[i + 1];
            totalSeats[i] = totalSeats[i + 1];
        }

        sessionIds[count - 1] = 0;
        movieTitles[count - 1] = "";
        hallIds[count - 1] = 0;
        sessionDates[count - 1] = DateTime.MinValue;
        ticketPrices[count - 1] = 0;
        soldSeats[count - 1] = 0;
        totalSeats[count - 1] = 0;

        count--;
        UnsavedChange = true;
        Console.WriteLine("Запис видалено.");
    }





    static void AddHallCategory()
    {
        if (!RequireAdmin()) { return; }


        if (hallCatCount == CatCapacity)
        {
            Console.WriteLine("Довідник залів заповнений");
            return;
        }

        string name = "";
        while (true)
        {
            Console.Write("Назва залу: ");
            string raw = Console.ReadLine();
            if (raw != null)
            {
                name = raw.Trim();
            }
            if (name.Length >= 2)
            {
                break;
            }
            Console.WriteLine("Помилка! Введіть назву залу - не менше 2 символів");
        }

        for (int i = 0; i < hallCatCount; i++)
        {
            if (hallCatNames[i].ToLower() == name.ToLower())
            {
                Console.WriteLine("Така назва залу вже є у довіднику.");
                return;
            }
        }

        hallCatIds[hallCatCount] = nextHallCatId;
        hallCatNames[hallCatCount] = name;
        hallCatActive[hallCatCount] = true;

        hallCatCount++;
        nextHallCatId++;
        UnsavedChange = true;
        Console.WriteLine($"Додано зал {name} з кодом {hallCatIds[hallCatCount - 1]}");
    }

    static void PrintHallsCats()
    {
        if (!RequireAdmin()) { return; }


        if (hallCatCount == 0)
        {
            Console.WriteLine("Довідник залів порожній");
            return;
        }

        Console.WriteLine("№  | Код | Назва залу           | Статус");
        Console.WriteLine("------------------------------------------");
        for (int i = 0; i < hallCatCount; i++)
        {
            string status = "активний";
            if (!hallCatActive[i])
            {
                status = "вимкнений";
            }
            Console.WriteLine($"{(i + 1),-2} | {hallCatIds[i],-3} | {hallCatNames[i],-20} | {status}");
        }
    }


    static string HallName(int id)
    {
        for (int i = 0; i < hallCatCount; i++)
        {
            if (hallCatIds[i] == id)
            {
                return hallCatNames[i];
            }
        }
        return "";
    }

    static void TurnONOFF()
    {
        if (!RequireAdmin()) { return; }

        if (hallCatCount == 0)
        {
            Console.WriteLine("Довідник залів порожній");
            return;
        }

        PrintHallsCats();
        int num = ReadInt("Введіть номер позиції для увімкнення/вимкнення: ");
        if (num < 1 || num > hallCatCount)
        {
            Console.WriteLine("Неправильний номер позиції");
            return;
        }

        int idx = num - 1;
        hallCatActive[idx] = !hallCatActive[idx];
        UnsavedChange = true;
        if (hallCatActive[idx])
        {
            Console.WriteLine($"Зал {hallCatNames[idx]} увімкнено");
        }
        else
        {
            Console.WriteLine($"Зал {hallCatNames[idx]} вимкнено");
        }
    }


    static int HallIndex(int id)
    {
        for (int i = 0; i < hallCatCount; i++)
        {
            if (hallCatIds[i] == id)
            {
                return i;
            }
        }
        return -1;
    }

    static double[,] SessionsMassive(int mode)
    {
        double[,] MonthHall = new double[hallCatCount, 12];
        for (int k = 0; k < count; k++)
        {
            int row = HallIndex(hallIds[k]);
            int col = sessionDates[k].Month - 1;
            if (row >= 0 && col >= 0 && col < 12)
            {
                if (mode == 1)
                {
                    MonthHall[row, col] += 1;
                }
                else
                {
                    MonthHall[row, col] += soldSeats[k] * ticketPrices[k];
                }
            }
        }
        return MonthHall;
    }

    static void SummaryMH(int mode)
    {
        if (hallCatCount == 0)
        {
            Console.WriteLine("Довідник залів порожній");
            return;
        }

        double[,] MonthHall = SessionsMassive(mode);
        int rows = MonthHall.GetLength(0);
        int cols = MonthHall.GetLength(1);

        if (mode == 1)
        {
            Console.WriteLine("=== Зведена таблиця: Кількість сеансів (Зали / Місяці) ===");
        }
        else
        {
            Console.WriteLine("=== Зведена таблиця: Касовий збір, грн (Зали / Місяці) ===");
        }

        Console.Write("Зал\t\t");
        for (int j = 0; j < cols; j++)
        {
            Console.Write($"М{j + 1}\t");
        }
        Console.WriteLine("Разом");

        double[] colTotals = new double[cols];
        double grandTotal = 0;

        for (int i = 0; i < rows; i++)
        {
            double rowTotal = 0;
            Console.Write($"{hallCatNames[i]}\t");

            for (int j = 0; j < cols; j++)
            {
                double val = MonthHall[i, j];
                Console.Write($"{val}\t");
                rowTotal += val;
                colTotals[j] += val;
            }

            Console.WriteLine(rowTotal);
            grandTotal += rowTotal;
        }

        Console.Write("Разом\t\t");
        double colSumCheck = 0;
        for (int j = 0; j < cols; j++)
        {
            Console.Write($"{colTotals[j]}\t");
            colSumCheck += colTotals[j];
        }
        Console.WriteLine(grandTotal);

        Console.WriteLine($"Сума рядків = {grandTotal} | Сума стовпців = {colSumCheck}");
        if (grandTotal == colSumCheck)
        {
            Console.WriteLine("Сума підсумків рядків дорівнює сумі підсумків стовпців");
        }
        else
        {
            Console.WriteLine("Суми рядків і стовпців не збігаються");
        } 
    }
    

    

    static string Normalize(string input)
        {
            if (input == null)
            {
                return "";
            }

            string text = input.Trim();
            while (text.Contains("  "))
            {
                text = text.Replace("  ", " ");
            }
            return text;
        }

    static bool IsValidText(string value)
        {
            if (value == null)
            {
                return false;
            }

            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letters = letters + 1;
                }
                else if (c != ' ' && c != '-' && c != '\'' && c != '’')
                {
                    return false;
                }
            }

            if (letters < 2)
            {
                return false;
            }

            return true;
        }
    static string Fit(string value, int width)
        {
            if (value == null)
            {
                value = "";
            }

            if (value.Length <= width)
            {
                string result = value;
                while (result.Length < width)
                {
                    result = result + " ";
                }
                return result;
            }

            return value.Substring(0, width - 3) + "...";
        }

    static bool MatchingSearch(string text, string query, bool startsWithOnly)
    {
        if (text == null || query == null)
        {
            return false;
        }

        string a = text.ToLower();
        string b = query.ToLower();

        if (b.Length == 0)
        {
            return false;
        }

        if (startsWithOnly)
        {
            return a.StartsWith(b);
        }
        else
        {
            return a.Contains(b);
        }
    }

    static void SearchSessionsMulti()
    {
        if (count == 0)
        {
            Console.WriteLine("Пуста таблиця.");
            return;
        }

        Console.Write("Введіть пошуковий запит: ");
        string query = Normalize(Console.ReadLine());
        if (query.Length == 0)
        {
            Console.WriteLine("Пошук не може бути порожнім.");
            return;
        }

        Console.WriteLine("Режим: 1 — будь-де в рядку, 2 — з початку значення");
        int mode = ReadInt("Оберіть режим (1 або 2): ");
        bool startsWithOnly = false;
        if (mode == 2)
        {
            startsWithOnly = true;
        }

        int found = 0;
        for (int i = 0; i < count; i++)
        {
            string normTitle = Normalize(movieTitles[i]);
            string normHall = Normalize(HallName(hallIds[i]));

            bool matchTitle = MatchingSearch(normTitle, query, startsWithOnly);
            bool matchHall = MatchingSearch(normHall, query, startsWithOnly);

            if (matchTitle || matchHall)
            {
                string fieldInfo = "";
                if (matchTitle && matchHall)
                {
                    fieldInfo = "назва фільму, зал";
                }
                else if (matchTitle)
                {
                    fieldInfo = "назва фільму";
                }
                else
                {
                    fieldInfo = "зал";
                }

                Console.WriteLine( $"{i + 1,2} | Код {sessionIds[i],3} | {Fit(normTitle, 20)} |  + {Fit(normHall, 14)} | {ticketPrices[i],6} грн | Збіг: {fieldInfo}" );
                found = found + 1;
            }
        }

        if (found == 0)
        {
            Console.WriteLine($"За запитом {query} нічого не знайдено.");
        }
        else
        {
            Console.WriteLine($"\nЗнайдено записів: {found}");
        }
    }




    static void CharCodes()
    {
        Console.Write("Введіть рядок для досліду: ");
        string text = Console.ReadLine();
        if (text == null || text.Length == 0)
        {
            Console.WriteLine("Рядок порожній.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Символ   | Код Unicode | Байтів у UTF-8");
        Console.WriteLine("-----------------------------------------");

        int symbols = 0;
        int i = 0;
        while (i < text.Length)
        {
            string symbol;
            int code;

            if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                symbol = text.Substring(i, 2);
                code = char.ConvertToUtf32(text[i], text[i + 1]);
                i += 2;
            }
            else
            {
                symbol = text[i].ToString();
                code = (int)text[i];
                i++;
            }

            int bytes = Encoding.UTF8.GetByteCount(symbol);

            string shown = symbol;
            if (symbol == " ")
            {
                shown = "пробіл";
            }

            Console.WriteLine($"{shown,-8} | {code,-11} | {bytes}");
            symbols++;
        }

        Console.WriteLine();
        Console.WriteLine($"Довжина: {text.Length}");
        Console.WriteLine($"Символів: {symbols}");
        Console.WriteLine($"Розмір у UTF-8: {Encoding.UTF8.GetByteCount(text)} байтів");
    }


    static int PasswordHash(string password)
    {
        int hash = 7;
        for (int i = 0; i < password.Length; i++)
        {
            hash = hash * 31 + (int)password[i];
        }
        return hash;
    }


    static void CreateFirstAdmin()
    {
        if (userCount > 0)
        {
            return;
        }

        userIds[userCount] = nextUserId;
        logins[userCount] = "admin";
        hashes[userCount] = PasswordHash("admin");
        fullNames[userCount] = "Адміністратор системи";
        roles[userCount] = RoleAdmin;
        userActive[userCount] = true;

        userCount++;
        nextUserId++;

        Console.WriteLine("Сховище користувачів порожнє — створено адміністратора.");
        Console.WriteLine("Логін: admin, пароль: admin");
        Console.WriteLine();
    }


    static string ReadText(string prompt, int minLength, int maxLength)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = Normalize(Console.ReadLine());
            if (text.Length >= minLength && text.Length <= maxLength)
            {
                return text;
            }
            Console.WriteLine($"Помилка! Довжина має бути від {minLength} до {maxLength} символів.");
        }
    }


    static void Hash()
    {
        Console.WriteLine("Вводьте паролі по одному (порожній Enter — завершити).");
        while (true)
        {
            Console.Write("Пароль: ");
            string text = Console.ReadLine();
            if (text == null || text == "")
            {
                break;
            }

            int sum = 0;
            for (int i = 0; i < text.Length; i++)
            {
                sum += (int)text[i];
            }

            Console.WriteLine($"Відбиток = {PasswordHash(text)}|проста сума кодів = {sum}");
        }
    }


    static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        string password = "";
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password;
            }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
                continue;
            }
            if (char.IsControl(key.KeyChar) || key.KeyChar == '\0')
            {
                continue;
            }
            password += key.KeyChar;
            Console.Write("*");
        }
    }

    static bool Register()
    {
        if (userCount == UserCapacity)
        {
            Console.WriteLine("Більше користувачів додати не можна.");
            return false;
        }

        string login = ReadText("Логін: ", 3, 20);
        for (int i = 0; i < userCount; i++)
        {
            if (logins[i].ToLower() == login.ToLower())
            {
                Console.WriteLine("Такий логін уже зайнятий.");
                return false;
            }
        }

        string password = ReadPassword("Пароль: ");
        if (password.Length < 4)
        {
            Console.WriteLine("Пароль закороткий.");
            return false;
        }

        userIds[userCount] = nextUserId;
        logins[userCount] = login;
        hashes[userCount] = PasswordHash(password);
        fullNames[userCount] = ReadText("Прізвище та ім'я: ", 2, 40);
        roles[userCount] = RoleUser;
        userActive[userCount] = true;

        userCount++;
        nextUserId++;
        UnsavedChange = true;
        Console.WriteLine($"Користувача {login} створено.");
        return true;
    }

    static int Login()
    {
        string login = ReadText("Логін: ", 1, 20);
        string password = ReadPassword("Пароль: ");
        int hash = PasswordHash(password);

        for (int i = 0; i < userCount; i++)
        {
            if (logins[i].ToLower() == login.ToLower()
                && hashes[i] == hash
                && userActive[i])
            {
                return i;
            }
        }

        Console.WriteLine("Неправильний логін або пароль.");
        return -1;
    }



    static bool IsAdmin()
    {
        if (currentUser < 0 || currentUser >= userCount)
        {
            return false;
        }
        return userActive[currentUser] && roles[currentUser] == RoleAdmin;
    }

    static bool RequireAdmin()
    {
        if (IsAdmin())
        {
            return true;
        }
        Console.WriteLine("Доступ заборонено: ця дія доступна лише адміністратору.");
        return false;
    }

    static void ChangePassword()
    {
        if (currentUser < 0)
        {
            Console.WriteLine("Спочатку увійдіть у систему.");
            return;
        }

        string current = ReadPassword("Поточний пароль: ");
        if (PasswordHash(current) != hashes[currentUser])
        {
            Console.WriteLine("Неправильний поточний пароль. Пароль не змінено.");
            return;
        }

        string first = ReadPassword("Новий пароль: ");
        if (first.Length < 4)
        {
            Console.WriteLine("Пароль закороткий (мінімум 4 символи). Пароль не змінено.");
            return;
        }

        string second = ReadPassword("Повторіть новий пароль: ");
        if (first != second)
        {
            Console.WriteLine("Паролі не збігаються. Пароль не змінено.");
            return;
        }

        hashes[currentUser] = PasswordHash(first);
        UnsavedChange = true;
        Console.WriteLine("Пароль успішно змінено.");
    }

    static string PathTo(string name)
    {
        return Path.Combine(AppContext.BaseDirectory, name);
    }

    static void SaveSessions()
    {
        string path = PathTo("sessions.txt");
        string[] lines = new string[count];

        for (int i = 0; i < count; i++)
        {
            lines[i] = sessionIds[i] + ";"
                + movieTitles[i] + ";"
                + hallIds[i] + ";"
                + sessionDates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) + ";"
                + ticketPrices[i].ToString(CultureInfo.InvariantCulture) + ";"
                + soldSeats[i] + ";"
                + totalSeats[i];
        }

        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено сеансів: {count}.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося зберегти сеанси: {e.Message}");
        }
    }


    static void LoadSessions()
    {
        string path = PathTo("sessions.txt");
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл сеансів не знайдено, починаємо з порожнього сховища.");
            return;
        }

        string[] lines;
        try
        {
            lines = File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося прочитати файл сеансів: {e.Message}");
            return;
        }

        count = 0;
        nextId = 1;

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim().Length == 0) continue;
            if (count == Capacity) break;

            string[] parts = lines[i].Split(';');
            if (parts.Length != 7) continue;

            if (!int.TryParse(parts[0], out int id)) continue;
            string title = parts[1];
            if (!int.TryParse(parts[2], out int hallId)) continue;
            if (!DateTime.TryParseExact(parts[3], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt)) continue;
            if (!double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double price)) continue;
            if (!int.TryParse(parts[5], out int sold)) continue;
            if (!int.TryParse(parts[6], out int total)) continue;

            sessionIds[count] = id;
            movieTitles[count] = title;
            hallIds[count] = hallId;
            sessionDates[count] = dt;
            ticketPrices[count] = price;
            soldSeats[count] = sold;
            totalSeats[count] = total;

            count++;
            if (id >= nextId)
            {
                nextId = id + 1;
            }
        }

        Console.WriteLine($"Завантажено сеансів: {count}.");
    }



    static void SaveHalls()
    {
        string path = PathTo("halls.txt");
        string[] lines = new string[hallCatCount];

        for (int i = 0; i < hallCatCount; i++)
        {
            lines[i] = hallCatIds[i] + ";"
                + hallCatNames[i] + ";"
                + hallCatActive[i];
        }

        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено залів: {hallCatCount}.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося зберегти довідник залів: {e.Message}");
        }
    }

    static void LoadHalls()
    {
        string path = PathTo("halls.txt");
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл довідника залів не знайдено.");
            return;
        }

        string[] lines;
        try
        {
            lines = File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося прочитати довідник залів: {e.Message}");
            return;
        }

        hallCatCount = 0;
        nextHallCatId = 1;

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim().Length == 0) continue;
            if (hallCatCount == CatCapacity) break;

            string[] parts = lines[i].Split(';');
            if (parts.Length != 3) continue;

            if (!int.TryParse(parts[0], out int id)) continue;
            string name = parts[1];
            if (!bool.TryParse(parts[2], out bool active)) continue;

            hallCatIds[hallCatCount] = id;
            hallCatNames[hallCatCount] = name;
            hallCatActive[hallCatCount] = active;

            hallCatCount++;
            if (id >= nextHallCatId)
            {
                nextHallCatId = id + 1;
            }
        }

        Console.WriteLine($"Завантажено залів: {hallCatCount}.");
    }

    static void SaveUsers()
    {
        string path = PathTo("users.txt");
        string[] lines = new string[userCount];

        for (int i = 0; i < userCount; i++)
        {
            lines[i] = userIds[i] + ";"
                + logins[i] + ";"
                + hashes[i] + ";"
                + fullNames[i] + ";"
                + roles[i] + ";"
                + userActive[i];
        }

        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено користувачів: {userCount}.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
        }
    }

    static void LoadUsers()
    {
        string path = PathTo("users.txt");
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл користувачів не знайдено.");
            return;
        }

        string[] lines;
        try
        {
            lines = File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося прочитати файл користувачів: {e.Message}");
            return;
        }

        userCount = 0;
        nextUserId = 1;

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim().Length == 0) continue;
            if (userCount == UserCapacity) break;

            string[] parts = lines[i].Split(';');
            if (parts.Length != 6) continue;

            if (!int.TryParse(parts[0], out int id)) continue;
            string login = parts[1];
            if (!int.TryParse(parts[2], out int hash)) continue;
            string fullName = parts[3];
            string role = parts[4];
            if (!bool.TryParse(parts[5], out bool active)) continue;

            userIds[userCount] = id;
            logins[userCount] = login;
            hashes[userCount] = hash;
            fullNames[userCount] = fullName;
            roles[userCount] = role;
            userActive[userCount] = active;

            userCount++;
            if (id >= nextUserId)
            {
                nextUserId = id + 1;
            }
        }

        Console.WriteLine($"Завантажено користувачів: {userCount}.");
    }

    static void SaveAll()
    {
        SaveHalls();
        SaveUsers();
        SaveSessions();
        UnsavedChange = false;
    }

    static void LoadAll()
    {
        LoadHalls();
        LoadUsers();
        LoadSessions();
        UnsavedChange = false;
    }



    static void SaveBeforeExit()
    {
        if (!UnsavedChange)
        {
            return;
        }

        Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
        string answer = Console.ReadLine();
        if (answer != null && answer.Trim().ToLower() == "так")
        {
            SaveAll();
        }
    }

    static string Escape(string value)
    {
        if (value == null)
        {
            return "";
        }

        bool needsQuotes = value.Contains(CsvSeparator)
            || value.Contains("\"")
            || value.Contains("\n")
            || value.Contains("\r");

        if (!needsQuotes)
        {
            return value;
        }

        string escaped = value.Replace("\"", "\"\"");
        return "\"" + escaped + "\"";
    }


    static void ExportSessionsCsv()
    {
        if (!RequireAdmin()) { return; }

        string path = PathTo("sessions.csv");
        string[] lines = new string[count + 1];

        lines[0] = string.Join(
            CsvSeparator,
            "Код",
            "Назва фільму",
            "Код залу",
            "Дата й час",
            "Ціна",
            "Продано",
            "Усього");

        for (int i = 0; i < count; i++)
        {
            lines[i + 1] = string.Join(
                CsvSeparator,
                sessionIds[i].ToString(CultureInfo.InvariantCulture),
                Escape(movieTitles[i]),
                hallIds[i].ToString(CultureInfo.InvariantCulture),
                sessionDates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
                ticketPrices[i].ToString("F2", CultureInfo.InvariantCulture),
                soldSeats[i].ToString(CultureInfo.InvariantCulture),
                totalSeats[i].ToString(CultureInfo.InvariantCulture));
        }

        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Вивантажено сеансів: {count}");
            Console.WriteLine($"Файл: {path}");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("Помилка експорту: папку для файлу не знайдено.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Помилка експорту: недостатньо прав на запис у файл або папку.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Помилка вводу-виводу при записі CSV: {e.Message}");
            Console.WriteLine("Можливо, файл відкритий у Microsoft Excel або LibreOffice.");
        }
    }


    static void ImportSessionsCsv()
    {
        if (!RequireAdmin()) { return; }

        Console.WriteLine("Оберіть режим імпорту:");
        Console.WriteLine("1 - Додати прочитані записи до наявних");
        Console.WriteLine("2 - Замінити наявні записи прочитаними");
        int mode = ReadInt("Ваш вибір: ");
        if (mode != 1 && mode != 2)
        {
            Console.WriteLine("Некоректний режим імпорту. Операцію скасовано.");
            return;
        }

        string path = PathTo("sessions.csv");
        string[] lines;

        try
        {
            lines = File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Файл CSV не знайдено: {path}");
            return;
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine($"Папку не знайдено для шляху: {path}");
            return;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Немає прав на читання файлу: {path}");
            return;
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося прочитати CSV-файл: {e.Message}");
            Console.WriteLine("Можливо, файл заблокований іншою програмою.");
            return;
        }

        int[] tempIds = new int[Capacity];
        string[] tempTitles = new string[Capacity];
        int[] tempHalls = new int[Capacity];
        DateTime[] tempDates = new DateTime[Capacity];
        double[] tempPrices = new double[Capacity];
        int[] tempSold = new int[Capacity];
        int[] tempTotal = new int[Capacity];
        int tempCount = 0;

        string[] rejectReasons = new string[lines.Length];
        int rejectedCount = 0;
        int readLinesCount = 0;
        int overflowCount = 0;
        bool reachedCapacity = false;

        int startIndex = 0;
        if (lines.Length > 0)
        {
            string firstLine = lines[0].TrimStart('\uFEFF').Trim();
            if (firstLine.Length > 0)
            {
                string[] firstParts = firstLine.Split(new string[] { CsvSeparator }, StringSplitOptions.None);
                if (!int.TryParse(firstParts[0].Trim(), out _))
                {
                    startIndex = 1;
                }
            }
        }

        for (int i = startIndex; i < lines.Length; i++)
        {
            string rawLine = lines[i];
            if (i == 0)
            {
                rawLine = rawLine.TrimStart('\uFEFF');
            }

            if (rawLine.Trim().Length == 0)
            {
                continue;
            }

            readLinesCount++;
            int lineNumber = i + 1;

            if (reachedCapacity)
            {
                overflowCount++;
                rejectedCount++;
                rejectReasons[rejectedCount - 1] = $"рядок {lineNumber}: перевищено місткість сховища ({Capacity})";
                continue;
            }

            string[] parts = rawLine.Split(new string[] { CsvSeparator }, StringSplitOptions.None);
            if (parts.Length != 7)
            {
                rejectedCount++;
                rejectReasons[rejectedCount - 1] = $"рядок {lineNumber}: полів {parts.Length} замість 7";
                continue;
            }

            if (!int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
            {
                rejectedCount++;
                rejectReasons[rejectedCount - 1] = $"рядок {lineNumber}: «{parts[0].Trim()}» не є коректним цілим числом (код)";
                continue;
            }

            string title = parts[1].Trim();
            if (title.Length >= 2 && title.StartsWith("\"") && title.EndsWith("\""))
            {
                title = title.Substring(1, title.Length - 2).Replace("\"\"", "\"");
            }
            title = Normalize(title);
            if (!IsValidText(title))
            {
                rejectedCount++;
                rejectReasons[rejectedCount - 1] = $"рядок {lineNumber}: некоректна назва фільму «{parts[1]}»";
                continue;
            }

            if (!int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int hallId))
            {
                rejectedCount++;
                rejectReasons[rejectedCount - 1] = $"рядок {lineNumber}: «{parts[2].Trim()}» не є коректним кодом залу";
                continue;
            }

            if (!DateTime.TryParseExact(
                parts[3].Trim(),
                new string[] { "dd.MM.yyyy HH:mm", "dd.MM.yyyy" },
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dt))
            {
                rejectedCount++;
                rejectReasons[rejectedCount - 1] = $"рядок {lineNumber}: дата «{parts[3].Trim()}» має некоректний формат або не існує";
                continue;
            }

            if (!double.TryParse(parts[4].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || price <= 0 || price > 10000)
            {
                rejectedCount++;
                rejectReasons[rejectedCount - 1] = $"рядок {lineNumber}: ціна «{parts[4].Trim()}» некоректна";
                continue;
            }

            if (!int.TryParse(parts[5].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int sold) || sold < 0)
            {
                rejectedCount++;
                rejectReasons[rejectedCount - 1] = $"рядок {lineNumber}: кількість проданих місць «{parts[5].Trim()}» некоректна";
                continue;
            }

            if (!int.TryParse(parts[6].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int total) || total < 1 || total > 80 || sold > total)
            {
                rejectedCount++;
                rejectReasons[rejectedCount - 1] = $"рядок {lineNumber}: кількість місць «{parts[6].Trim()}» некоректна";
                continue;
            }

            int availableSlots = (mode == 2) ? Capacity : (Capacity - count);
            if (tempCount >= availableSlots)
            {
                reachedCapacity = true;
                overflowCount++;
                rejectedCount++;
                rejectReasons[rejectedCount - 1] = $"рядок {lineNumber}: не вистачає місця у сховищі";
                continue;
            }

            tempIds[tempCount] = id;
            tempTitles[tempCount] = title;
            tempHalls[tempCount] = hallId;
            tempDates[tempCount] = dt;
            tempPrices[tempCount] = price;
            tempSold[tempCount] = sold;
            tempTotal[tempCount] = total;
            tempCount++;
        }

        if (mode == 2)
        {
            count = 0;
            nextId = 1;
            for (int i = 0; i < Capacity; i++)
            {
                sessionIds[i] = 0;
                movieTitles[i] = "";
                hallIds[i] = 0;
                sessionDates[i] = DateTime.MinValue;
                ticketPrices[i] = 0;
                soldSeats[i] = 0;
                totalSeats[i] = 0;
            }
        }

        for (int i = 0; i < tempCount; i++)
        {
            sessionIds[count] = tempIds[i];
            movieTitles[count] = tempTitles[i];
            hallIds[count] = tempHalls[i];
            sessionDates[count] = tempDates[i];
            ticketPrices[count] = tempPrices[i];
            soldSeats[count] = tempSold[i];
            totalSeats[count] = tempTotal[i];

            count++;
            if (tempIds[i] >= nextId)
            {
                nextId = tempIds[i] + 1;
            }
        }

        if (tempCount > 0 || mode == 2)
        {
            UnsavedChange = true;
        }

        Console.WriteLine("\n=== Звіт про імпорт CSV ===");
        Console.WriteLine($"Прочитано рядків даних: {readLinesCount}");
        Console.WriteLine($"Прийнято: {tempCount}");
        Console.WriteLine($"Відкинуто: {rejectedCount}");

        for (int i = 0; i < rejectedCount; i++)
        {
            Console.WriteLine($"  - {rejectReasons[i]}");
        }

        if (overflowCount > 0)
        {
            Console.WriteLine($"Увага: сховище заповнене, завантажено {tempCount} записів; рядків поза межами місткості: {overflowCount}.");
        }
    }

}


            
    



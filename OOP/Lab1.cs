using System;
using System.Globalization;
using System.Text;

namespace Lab01
{
    class Lab1
    {
        static void Main(string[] args)
        {
            // Налаштування кодування UTF-8 для коректного відображення та введення кирилиці в консолі
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool isRunning = true;

            // Головний цикл програми, що забезпечує повернення до меню після виконання обраного завдання
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("      ЛАБОРАТОРНА РОБОТА 1 (ВИСОКИЙ РІВЕНЬ)   ");
                Console.WriteLine("==============================================");
                Console.WriteLine("1. Функція однієї змінної f(x) = x^2 (+ статистика)");
                Console.WriteLine("2. Функція двох змінних f(x1, x2) = x1^2 + e^x2 (+ статистика)");
                Console.WriteLine("3. Факторіал числа та сума факторіалів");
                Console.WriteLine("4. Пошук досконалих чисел у діапазоні");
                Console.WriteLine("5. Аналіз введеного тексту");
                Console.WriteLine("0. Вихід");
                Console.WriteLine("==============================================");
                Console.Write("Оберіть пункт меню: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                // Вибір та запуск відповідного підпрограмного модуля
                switch (choice)
                {
                    case "1":
                        Task1();
                        break;
                    case "2":
                        Task2();
                        break;
                    case "3":
                        Task3();
                        break;
                    case "4":
                        Task4();
                        break;
                    case "5":
                        Task5();
                        break;
                    case "0":
                        isRunning = false;
                        continue;
                    default:
                        Console.WriteLine("Невірний вибір. Введіть число від 0 до 5.");
                        break;
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися до меню...");
                Console.ReadKey();
            }
        }

        // Завдання 1: табулювання функції однієї змінної f(x) = x^2 та збір статистики (достатній рівень)
        static void Task1()
        {
            Console.WriteLine("--- Завдання 1: f(x) = x^2 ---");
            double xMin = ReadDouble("Введіть початкове значення Xmin: ");
            double xMax = ReadDouble("Введіть кінцеве значення Xmax: ");
            double dx = ReadDouble("Введіть приріст dX: ");

            // Перевірка коректності меж інтервалу та величини кроку
            if (dx <= 0 || xMin > xMax)
            {
                Console.WriteLine("Помилка: крок dX має бути > 0, а Xmin <= Xmax.");
                return;
            }

            // Змінні для накопичення статистичних показників функції
            double minVal = double.MaxValue;
            double maxVal = double.MinValue;
            double sum = 0;
            int count = 0;
            int positiveCount = 0;
            int negativeCount = 0;

            Console.WriteLine("\nРезультати обчислень:");
            Console.WriteLine("----------------------");
            Console.WriteLine($"{"X",8} | {"Y",10}");
            Console.WriteLine("----------------------");

            // Послідовний перебір значень аргументу x із кроком dx (1e-9 компенсує похибку типу double)
            double x = xMin;
            while (x <= xMax + 1e-9)
            {
                double y = Math.Pow(x, 2);
                Console.WriteLine($"{x,8:F2} | {y,10:F2}");

                // Оновлення мінімального, максимального значень, суми та лічильників знаку
                if (y < minVal) minVal = y;
                if (y > maxVal) maxVal = y;
                sum += y;
                count++;

                if (y > 0) positiveCount++;
                else if (y < 0) negativeCount++;

                x += dx;
            }

            Console.WriteLine("----------------------");
            PrintStatistics(minVal, maxVal, sum / count, positiveCount, negativeCount);
        }

        // Завдання 2: табулювання функції двох змінних f(x1, x2) = x1^2 + e^x2 та збір статистики
        static void Task2()
        {
            Console.WriteLine("--- Завдання 2: f(x1, x2) = x1^2 + e^x2 ---");
            double x1Min = ReadDouble("Введіть початкове значення X1min: ");
            double x1Max = ReadDouble("Введіть кінцеве значення X1max: ");
            double dx1 = ReadDouble("Введіть приріст dX1: ");

            double x2Min = ReadDouble("Введіть початкове значення X2min: ");
            double x2Max = ReadDouble("Введіть кінцеве значення X2max: ");
            double dx2 = ReadDouble("Введіть приріст dX2: ");

            // Перевірка коректності діапазонів і кроків для обох змінних
            if (dx1 <= 0 || dx2 <= 0 || x1Min > x1Max || x2Min > x2Max)
            {
                Console.WriteLine("Помилка: кроки мають бути > 0, а мінімальні значення <= максимальних.");
                return;
            }

            // Ініціалізація змінних для обчислення статистики результатів
            double minVal = double.MaxValue;
            double maxVal = double.MinValue;
            double sum = 0;
            int count = 0;
            int positiveCount = 0;
            int negativeCount = 0;

            Console.WriteLine("\nРезультати обчислень:");
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"{"x1",7} | {"x2",8} | {"y",12}");
            Console.WriteLine("---------------------------------");

            // Зовнішній цикл змінює x1, внутрішній — проходить усі значення x2 для кожного x1
            double x1 = x1Min;
            while (x1 <= x1Max + 1e-9)
            {
                double x2 = x2Min;
                while (x2 <= x2Max + 1e-9)
                {
                    double y = Math.Pow(x1, 2) + Math.Exp(x2);
                    Console.WriteLine($"{x1,7:F2} | {x2,8:F2} | {y,12:F2}");

                    // Фіксація мінімуму, максимуму, загальної суми та знаку значення функції
                    if (y < minVal) minVal = y;
                    if (y > maxVal) maxVal = y;
                    sum += y;
                    count++;

                    if (y > 0) positiveCount++;
                    else if (y < 0) negativeCount++;

                    x2 += dx2;
                }
                x1 += dx1;
            }

            Console.WriteLine("---------------------------------");
            PrintStatistics(minVal, maxVal, sum / count, positiveCount, negativeCount);
        }

        // Завдання 3: обчислення факторіалу числа n та накопичувальної суми факторіалів від 1! до n!
        static void Task3()
        {
            Console.WriteLine("--- Завдання 3: Факторіал та сума факторіалів ---");
            int n = ReadInt("Введіть число n (від 1 до 20): ");

            // Обмеження до 20 запобігає переповненню 64-бітного цілого типу long
            if (n < 1 || n > 20)
            {
                Console.WriteLine("Помилка: число повинно бути в діапазоні від 1 до 20.");
                return;
            }

            long factorial = 1;
            long sumOfFactorials = 0;

            Console.WriteLine("\nОбчислення факторіалів та їх суми:");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine($"{"Число",5} | {"Факторіал",18} | {"Сума факторіалів",19}");
            Console.WriteLine("------------------------------------------------");

            // На кожній ітерації обчислюємо i! та додаємо його до загальної суми
            for (int i = 1; i <= n; i++)
            {
                factorial *= i;
                sumOfFactorials += factorial;
                Console.WriteLine($"{i,5} | {factorial,18} | {sumOfFactorials,19}");
            }

            Console.WriteLine("------------------------------------------------");
            Console.WriteLine($"\nФакторіал числа {n}: {factorial}");
            Console.WriteLine($"Сума всіх факторіалів від 1! до {n}!: {sumOfFactorials}");
        }

        // Завдання 4: пошук усіх досконалих чисел у заданому діапазоні та виведення їхніх дільників
        static void Task4()
        {
            Console.WriteLine("--- Завдання 4: Досконалі числа ---");
            int start = ReadInt("Введіть початок діапазону: ");
            int end = ReadInt("Введіть кінець діапазону: ");

            if (start > end)
            {
                Console.WriteLine("Помилка: початок діапазону має бути меншим або рівним кінцю.");
                return;
            }

            Console.WriteLine($"\nПошук досконалих чисел у діапазоні від {start} до {end}:");
            Console.WriteLine("---------------------------------------------");

            bool foundAny = false;

            // Перебираємо числа починаючи мінімум з 2, оскільки 1 не має власних дільників
            for (int number = Math.Max(2, start); number <= end; number++)
            {
                int sum = 0;
                string divisors = "";

                // Власні дільники числа не перевищують його половини (number / 2)
                for (int i = 1; i <= number / 2; i++)
                {
                    if (number % i == 0)
                    {
                        sum += i;
                        divisors += i + ", ";
                    }
                }

                // Якщо сума власних дільників дорівнює самому числу — число є досконалим
                if (sum == number)
                {
                    foundAny = true;
                    divisors = divisors.TrimEnd(' ', ',');
                    Console.WriteLine($"Знайдено досконале число: {number}");
                    Console.WriteLine($"Його дільники: {divisors}");
                    Console.WriteLine("---------------------------------------------");
                }
            }

            if (!foundAny)
            {
                Console.WriteLine("У заданому діапазоні досконалих чисел не знайдено.");
            }
        }

        // Завдання 5: підрахунок статистичних характеристик введеного рядка тексту
        static void Task5()
        {
            Console.WriteLine("--- Завдання 5: Аналіз тексту ---");
            Console.WriteLine("Введіть текст для аналізу:");
            string text = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Текст не може бути порожнім!");
                return;
            }

            // Загальна кількість символів у рядку включно з пробілами та розділовими знаками
            int charCount = text.Length;

            // Розбиття рядка за пробілами та розділовими знаками для підрахунку слів
            string[] words = text.Split(
                new char[] { ' ', '\t', ',', '.', '!', '?', ';', ':', '-', '(', ')', '"' },
                StringSplitOptions.RemoveEmptyEntries
            );
            int wordCount = words.Length;

            // Розбиття тексту за знаками кінця речення
            string[] sentences = text.Split(
                new char[] { '.', '!', '?' },
                StringSplitOptions.RemoveEmptyEntries
            );
            int sentenceCount = sentences.Length;

            // Посимвольний підрахунок голосних і приголосних літер українського алфавіту
            int vowelCount = 0;
            int consonantCount = 0;
            string vowels = "аеєиіїоуюяАЕЄИІЇОУЮЯ";
            string consonants = "бвгґджзйклмнпрстфхцчшщБВГҐДЖЗЙКЛМНПРСТФХЦЧШЩ";

            foreach (char c in text)
            {
                if (vowels.Contains(c))
                    vowelCount++;
                else if (consonants.Contains(c))
                    consonantCount++;
            }

            // Виведення результатів аналізу у вигляді форматованої таблиці
            Console.WriteLine("\nРезультати аналізу тексту:");
            Console.WriteLine("+-------------------------------+----------+");
            Console.WriteLine($"| {"Показник",-29} | {"Значення",8} |");
            Console.WriteLine("+-------------------------------+----------+");
            Console.WriteLine($"| {"Кількість символів",-29} | {charCount,8} |");
            Console.WriteLine($"| {"Кількість слів",-29} | {wordCount,8} |");
            Console.WriteLine($"| {"Кількість речень",-29} | {sentenceCount,8} |");
            Console.WriteLine($"| {"Кількість голосних літер",-29} | {vowelCount,8} |");
            Console.WriteLine($"| {"Кількість приголосних літер",-29} | {consonantCount,8} |");
            Console.WriteLine("+-------------------------------+----------+");
        }

        // Виведення зведеної статистики значень функції (вимога достатнього рівня)
        static void PrintStatistics(double min, double max, double avg, int positive, int negative)
        {
            Console.WriteLine("\nСтатистика функції:");
            Console.WriteLine($"Найменше значення:      {min:F2}");
            Console.WriteLine($"Найбільше значення:     {max:F2}");
            Console.WriteLine($"Середнє значення:       {avg:F2}");
            Console.WriteLine($"Кількість додатних:     {positive}");
            Console.WriteLine($"Кількість від'ємних:    {negative}");
        }

        // Допоміжний метод для безпечного зчитування дійсного числа з консолі (підтримує крапку і кому)
        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                    return value;

                Console.WriteLine("Некоректне значення. Спробуйте ще раз.");
            }
        }

        // Допоміжний метод для безпечного зчитування цілого числа з консолі
        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Некоректне ціле число. Спробуйте ще раз.");
            }
        }
    }
}
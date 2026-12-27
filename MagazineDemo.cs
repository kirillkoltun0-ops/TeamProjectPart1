using System;
using System.Diagnostics;

namespace TeamProjectPart1
{
    internal static class MagazineDemo
    {
        public static void Run()
        {
            Console.WriteLine("1. Краткая информация");
            Magazine magazine = new Magazine();
            Console.WriteLine(magazine.ToShortString());

            Console.WriteLine("\n2. Проверка периодичности");
            Console.WriteLine($"Weekly: {magazine[Frequency.Weekly]}");
            Console.WriteLine($"Monthly: {magazine[Frequency.Monthly]}");
            Console.WriteLine($"Yearly: {magazine[Frequency.Yearly]}");

            Console.WriteLine("\n3. Журнал после заполнения свойств");
            Person anna = new Person("Анна", "Орлова", new DateTime(1998, 4, 12));
            Person ivan = new Person("Иван", "Волков", new DateTime(1995, 9, 3));
            magazine.Name = "Мир науки";
            magazine.FrequencyInfo = Frequency.Weekly;
            magazine.ReleaseDate = new DateTime(2026, 12, 24);
            magazine.Circulation = 5000;
            magazine.AddArticles(new Article(anna, "Звёзды", 4.5));
            Console.WriteLine(magazine.ToString());

            Console.WriteLine("\n4. Журнал после добавления статей");
            magazine.AddArticles(
                new Article(ivan, "Планеты", 5.0),
                new Article(anna, "Кометы", 3.5));
            Console.WriteLine(magazine.ToString());

            Console.WriteLine("\n5. Сравнение массивов Article");
            Console.Write("Введите число строк: ");
            int rows, columns;
            if (!int.TryParse(Console.ReadLine(), out rows) || rows <= 0)
            {
                Console.WriteLine("Число строк должно быть целым и положительным.");
                return;
            }

            Console.Write("Введите число столбцов: ");
            if (!int.TryParse(Console.ReadLine(), out columns) || columns <= 0 ||
                (long)rows * columns > 1000000)
            {
                Console.WriteLine("Введите положительное целое число. Максимум 1 000 000 элементов.");
                return;
            }

            CompareArrays(rows, columns, anna);
        }

        static void CompareArrays(int rows, int columns, Person author)
        {
            int count = rows * columns;
            Article[] flat = new Article[count];
            Article[,] rectangular = new Article[rows, columns];
            Article[][] jagged = new Article[rows][];

            // Все три массива ссылаются на одни и те же статьи в одном порядке.
            for (int i = 0; i < rows; i++)
            {
                jagged[i] = new Article[columns];
                for (int j = 0; j < columns; j++)
                {
                    int k = i * columns + j;
                    Article article = new Article(author, "Наука", 1 + k % 5);
                    flat[k] = rectangular[i, j] = jagged[i][j] = article;
                }
            }

            int passes = Math.Max(5, 1000000 / count);
            Console.WriteLine($"Элементов в каждом массиве: {count}. Проходов: {passes}.");
            Measure("Одномерный", passes, () =>
            {
                double sum = 0;
                for (int i = 0; i < count; i++)
                    sum += flat[i].Rate;
                return sum;
            });

            Measure("Прямоугольный", passes, () =>
            {
                double sum = 0;
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < columns; j++)
                        sum += rectangular[i, j].Rate;
                return sum;
            });

            Measure("Ступенчатый", passes, () =>
            {
                double sum = 0;
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < columns; j++)
                        sum += jagged[i][j].Rate;
                return sum;
            });
        }

        static void Measure(string name, int passes, Func<double> sumRatings)
        {
            sumRatings(); // Первый вызов для прогрева, до начала измерения.
            double total = 0;
            Stopwatch timer = Stopwatch.StartNew();
            for (int i = 0; i < passes; i++)
                total += sumRatings();
            timer.Stop();
            Console.WriteLine($"{name}: {timer.Elapsed.TotalMilliseconds:F3} мс, " +
                              $"сумма рейтингов за проход: {total / passes}");
        }
    }
}


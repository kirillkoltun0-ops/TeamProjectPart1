using System;

namespace TeamProjectPart1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TestPerson();
            Console.WriteLine();
            MagazineDemo.Run();
        }

        static void TestPerson()
        {
            try
            {
                Console.Write("Введите число строк: ");
                int nrow;
                if (!int.TryParse(Console.ReadLine(), out nrow) || nrow <= 0)
                {
                    Console.WriteLine("Введите положительное целое число строк.");
                    return;
                }

                Console.Write("Введите число столбцов: ");
                int ncolumn;
                if (!int.TryParse(Console.ReadLine(), out ncolumn) || ncolumn <= 0 ||
                    (long)nrow * ncolumn > 1000000)
                {
                    Console.WriteLine("Нужны положительные размеры и не более 1 000 000 элементов.");
                    return;
                }

                Person[] arr1 = new Person[nrow * ncolumn];
                Person[,] arr2 = new Person[nrow, ncolumn];
                Person[][] arr3 = new Person[nrow][];

                for (int i = 0; i < nrow; i++)
                    arr3[i] = new Person[ncolumn];

                for (int i = 0; i < nrow * ncolumn; i++)
                    arr1[i] = new Person();

                for (int i = 0; i < nrow; i++)
                {
                    for (int j = 0; j < ncolumn; j++)
                    {
                        arr2[i, j] = new Person();
                        arr3[i][j] = new Person();
                    }
                }

                int t1 = Environment.TickCount;
                for (int i = 0; i < nrow * ncolumn; i++)
                    arr1[i].FirstName = "Иван";
                t1 = Environment.TickCount - t1;

                int t2 = Environment.TickCount;
                for (int i = 0; i < nrow; i++)
                    for (int j = 0; j < ncolumn; j++)
                        arr2[i, j].FirstName = "Иван";
                t2 = Environment.TickCount - t2;

                int t3 = Environment.TickCount;
                for (int i = 0; i < nrow; i++)
                    for (int j = 0; j < ncolumn; j++)
                        arr3[i][j].FirstName = "Иван";
                t3 = Environment.TickCount - t3;

                Console.WriteLine($"\nЧисло строк: {nrow}, число столбцов: {ncolumn}");
                Console.WriteLine($"Одномерный массив: {t1} мс");
                Console.WriteLine($"Двумерный прямоугольный массив: {t2} мс");
                Console.WriteLine($"Двумерный ступенчатый массив: {t3} мс");
            }
            catch(DateTimeException ex)
            {
                Console.WriteLine($"{ex.InvalidDate} - ОШИБКА. {ex.Message}");
            }
        }
    }
}

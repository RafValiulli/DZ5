using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TumakovDZ5
{
    public class Program
    {
        private static readonly HashSet<char> VowelChars = new HashSet<char>
    {
        'a', 'e', 'i', 'o', 'u', 'y', // Английские
        'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я' // Русские
    };
        // Методы для Упражнения 6.1 и Домашнего задания 6.1
        public static (int vowels, int consonants) CountVowelsAndConsonants<TEnumerable>(TEnumerable characters)
            where TEnumerable : IEnumerable<char> // Обобщенный метод для любой коллекции символов
        {
            int vowelCount = 0;
            int consonantCount = 0;

            foreach (char c in characters)
            {
                char lowerC = char.ToLower(c);
                if (char.IsLetter(lowerC))
                {
                    if (VowelChars.Contains(lowerC))
                    {
                        vowelCount++;
                    }
                    else
                    {
                        consonantCount++;
                    }
                }
            }
            return (vowelCount, consonantCount);
        }
        // Методы для Упражнения 6.2: Умножение матриц (int[,])
        public static void PrintMatrix(int[,] matrix)
        {
            if (matrix == null)
            {
                Console.WriteLine("Матрица пуста (null).");
                return;
            }
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j],4}");
                }
                Console.WriteLine();
            }
        }
        public static int[,] MultiplyMatrices(int[,] matrixA, int[,] matrixB)
        {
            if (matrixA == null || matrixB == null) return null; // Более компактная проверка

            int rowsA = matrixA.GetLength(0);
            int colsA = matrixA.GetLength(1);
            int rowsB = matrixB.GetLength(0);
            int colsB = matrixB.GetLength(1);

            if (colsA != rowsB)
            {
                Console.WriteLine($"Ошибка: Несовместимые размеры матриц. A ({rowsA}x{colsA}), B ({rowsB}x{colsB}).");
                return null;
            }

            int[,] resultMatrix = new int[rowsA, colsB];

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    for (int k = 0; k < colsA; k++)
                    {
                        resultMatrix[i, j] += matrixA[i, k] * matrixB[k, j];
                    }
                }
            }
            return resultMatrix;
        }
        // Методы для Домашнего задания 6.2
        public static void PrintMatrixLinkedList(LinkedList<LinkedList<int>> matrix)
        {
            if (matrix == null || !matrix.Any())
            {
                Console.WriteLine("Матрица LinkedList пуста.");
                return;
            }

            foreach (var rowList in matrix)
            {
                if (rowList == null) { Console.WriteLine(" (null row) "); continue; } // Обработка пустых строк
                foreach (var element in rowList)
                {
                    Console.Write($"{element,4}");
                }
                Console.WriteLine();
            }
        }
        public static LinkedList<LinkedList<int>> MultiplyMatricesLinkedList(LinkedList<LinkedList<int>> matrixA_LL, LinkedList<LinkedList<int>> matrixB_LL)
        {
            if (matrixA_LL == null || !matrixA_LL.Any() || matrixB_LL == null || !matrixB_LL.Any())
            {
                Console.WriteLine("Ошибка: Одна или обе матрицы LinkedList пусты.");
                return null;
            }

            // Конвертируем LinkedList<LinkedList<int>> в int[,]
            int rowsA = matrixA_LL.Count;
            int colsA = matrixA_LL.First().Count; // First() вместо First.Value для прямого доступа к LinkedList<int>
            int[,] matrixA = new int[rowsA, colsA];
            int r = 0;
            foreach (var row in matrixA_LL)
            {
                int c = 0;
                foreach (var val in row) matrixA[r, c++] = val;
                r++;
            }

            int rowsB = matrixB_LL.Count;
            int colsB = matrixB_LL.First().Count;
            int[,] matrixB = new int[rowsB, colsB];
            r = 0;
            foreach (var row in matrixB_LL)
            {
                int c = 0;
                foreach (var val in row) matrixB[r, c++] = val;
                r++;
            }
            int[,] resultMatrixArray = MultiplyMatrices(matrixA, matrixB);

            if (resultMatrixArray == null) return null;

            // Конвертируем результат обратно в LinkedList<LinkedList<int>>
            LinkedList<LinkedList<int>> resultMatrix_LL = new LinkedList<LinkedList<int>>();
            for (int i = 0; i < resultMatrixArray.GetLength(0); i++)
            {
                resultMatrix_LL.AddLast(new LinkedList<int>(
                    Enumerable.Range(0, resultMatrixArray.GetLength(1)).Select(j => resultMatrixArray[i, j])));
            }

            return resultMatrix_LL;
        }
        // Методы для Упражнения 6.3
        public static double[] CalculateMonthlyAverageTemperatures(double[,] temperatures)
        {
            int months = temperatures.GetLength(0);
            int daysInMonth = temperatures.GetLength(1);

            double[] monthlyAverages = new double[months];

            for (int i = 0; i < months; i++)
            {
                double sum = 0;
                for (int j = 0; j < daysInMonth; j++)
                {
                    sum += temperatures[i, j];
                }
                monthlyAverages[i] = sum / daysInMonth;
            }

            return monthlyAverages;
        }
        // Методы для Домашнего задания 6.3
        public static Dictionary<string, double> CalculateMonthlyAverageTemperaturesDictionary(Dictionary<string, double[]> monthlyTemperatures)
        {
            // Используем LINQ для создания нового словаря
            return monthlyTemperatures
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value != null && entry.Value.Any() ? entry.Value.Average() : 0.0
                );
        }
        // Методы для тестирования заданий
        public static void TestExercise6_1(string filePath)
        {
            Console.WriteLine($"Чтение файла: {filePath}");
            try
            {
                string fileContent = File.ReadAllText(filePath);
                char[] characters = fileContent.ToCharArray();
                var (vowels, consonants) = CountVowelsAndConsonants(characters);
                Console.WriteLine($"Содержимое файла: \"{fileContent}\"");
                Console.WriteLine($"Количество гласных: {vowels}");
                Console.WriteLine($"Количество согласных: {consonants}");
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка при чтении файла: {ex.Message}"); }
        }

        public static void TestHomework6_1(string filePath)
        {
            Console.WriteLine($"Чтение файла: {filePath}");
            try
            {
                string fileContent = File.ReadAllText(filePath);
                List<char> characters = fileContent.ToList();
                var (vowels, consonants) = CountVowelsAndConsonants(characters);
                Console.WriteLine($"Содержимое файла: \"{fileContent}\"");
                Console.WriteLine($"Количество гласных: {vowels}");
                Console.WriteLine($"Количество согласных: {consonants}");
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка при чтении файла: {ex.Message}"); }
        }

        public static void TestExercise6_2()
        {
            int[,] matrixA = { { 1, 2, 3 }, { 4, 5, 6 } }; // 2x3
            int[,] matrixB = { { 7, 8 }, { 9, 1 }, { 2, 3 } }; // 3x2

            Console.WriteLine("Матрица A:"); PrintMatrix(matrixA);
            Console.WriteLine("\nМатрица B:"); PrintMatrix(matrixB);

            var resultMatrix = MultiplyMatrices(matrixA, matrixB);
            if (resultMatrix != null)
            {
                Console.WriteLine("\nРезультат умножения A * B:"); PrintMatrix(resultMatrix);
            }

            Console.WriteLine("\nПопытка умножения несовместимых матриц:");
            int[,] matrixC = { { 1, 2 }, { 3, 4 } }; // 2x2
            int[,] matrixD = { { 1, 2, 3 } };      // 1x3
            Console.WriteLine("Матрица C (2x2):"); PrintMatrix(matrixC);
            Console.WriteLine("\nМатрица D (1x3):"); PrintMatrix(matrixD);
            MultiplyMatrices(matrixC, matrixD);
        }

        public static void TestHomework6_2()
        {
            var matrixA_LL = new LinkedList<LinkedList<int>>(new[]
            {
            new LinkedList<int>(new[] { 1, 2, 3 }),
            new LinkedList<int>(new[] { 4, 5, 6 })
        });

            var matrixB_LL = new LinkedList<LinkedList<int>>(new[]
            {
            new LinkedList<int>(new[] { 7, 8 }),
            new LinkedList<int>(new[] { 9, 1 }),
            new LinkedList<int>(new[] { 2, 3 })
        });

            Console.WriteLine("Матрица A (LinkedList):"); PrintMatrixLinkedList(matrixA_LL);
            Console.WriteLine("\nМатрица B (LinkedList):"); PrintMatrixLinkedList(matrixB_LL);

            var resultMatrix_LL = MultiplyMatricesLinkedList(matrixA_LL, matrixB_LL);
            if (resultMatrix_LL != null)
            {
                Console.WriteLine("\nРезультат умножения A * B (LinkedList):"); PrintMatrixLinkedList(resultMatrix_LL);
            }

            Console.WriteLine("\nПопытка умножения несовместимых матриц (LinkedList):");
            var matrixC_LL = new LinkedList<LinkedList<int>>(new[]
            {
            new LinkedList<int>(new[] { 1, 2 }),
            new LinkedList<int>(new[] { 3, 4 })
        });
            var matrixD_LL = new LinkedList<LinkedList<int>>(new[]
            {
            new LinkedList<int>(new[] { 1, 2, 3 })
        });

            Console.WriteLine("Матрица C (2x2 LinkedList):"); PrintMatrixLinkedList(matrixC_LL);
            Console.WriteLine("\nМатрица D (1x3 LinkedList):"); PrintMatrixLinkedList(matrixD_LL);
            MultiplyMatricesLinkedList(matrixC_LL, matrixD_LL);
        }

        public static void TestExercise6_3()
        {
            const int months = 12;
            const int days = 30;
            double[,] temperatures = new double[months, days];
            Random rand = new Random();

            Console.WriteLine("Генерация случайных температур для каждого дня года...");
            for (int i = 0; i < months; i++)
            {
                for (int j = 0; j < days; j++)
                {
                    temperatures[i, j] = rand.NextDouble() * (35.0 - (-10.0)) + (-10.0);
                }
            }

            double[] monthlyAverages = CalculateMonthlyAverageTemperatures(temperatures);

            Console.WriteLine("\nСредняя температура по месяцам:");
            for (int i = 0; i < months; i++)
            {
                Console.WriteLine($"Месяц {i + 1}: {monthlyAverages[i]:F2}°C");
            }

            Console.WriteLine("\nСредние температуры по месяцам (отсортированные по возрастанию):");
            monthlyAverages.OrderBy(avg => avg).ToList().ForEach(avg => Console.WriteLine($"{avg:F2}°C"));
        }

        public static void TestHomework6_3()
        {
            string[] monthNames = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                                "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
            const int daysInMonth = 30;
            Random rand = new Random();

            Console.WriteLine("Генерация случайных температур для словаря (Dictionary)...");
            Dictionary<string, double[]> monthlyTemperatures = monthNames.ToDictionary(
                month => month,
                month => Enumerable.Range(0, daysInMonth)
                                   .Select(_ => rand.NextDouble() * (35.0 - (-10.0)) + (-10.0))
                                   .ToArray()
            );

            var averageTemps = CalculateMonthlyAverageTemperaturesDictionary(monthlyTemperatures);

            Console.WriteLine("\nСредняя температура по месяцам (из Dictionary):");
            foreach (var entry in averageTemps)
            {
                Console.WriteLine($"{entry.Key}: {entry.Value:F2}°C");
            }

            Console.WriteLine("\nСредние температуры по месяцам (отсортированные по возрастанию):");
            averageTemps.Values.OrderBy(avg => avg).ToList().ForEach(avg => Console.WriteLine($"{avg:F2}°C"));
        }
        // Главный метод программы
        public static void Main(string[] args)
        {
            //Тестирование Упражнение 6.1
            Console.WriteLine("Упражнение 6.1: Подсчет гласных и согласных в файле (char[])");
            string filePath6_1 = args.Length > 0 ? args[0] : "testFile_6_1.txt";
            File.WriteAllText(filePath6_1, "Hello World! Привет Мир! C# programming.");
            TestExercise6_1(filePath6_1);
            File.Delete(filePath6_1);
            //Тестирование Домашнее задание 6.1
            Console.WriteLine("Домашнее задание 6.1: Подсчет гласных и согласных в файле (List<T>)");
            string filePathHW6_1 = "testFile_HW6_1.txt";
            File.WriteAllText(filePathHW6_1, "Using List<char> for counting vowels and consonants.");
            TestHomework6_1(filePathHW6_1);
            File.Delete(filePathHW6_1);
            //Тестирование Упражнение 6.2
            Console.WriteLine("Упражнение 6.2: Умножение матриц (int[,])");
            TestExercise6_2();
            //Тестирование Домашнее задание 6.2
            Console.WriteLine("Домашнее задание 6.2: Умножение матриц (LinkedList<LinkedList<T>>)");
            TestHomework6_2();
            //Тестирование Упражнение 6.3
            Console.WriteLine("Упражнение 6.3: Средняя температура за год (double[,])");
            TestExercise6_3();
            //Тестирование Домашнее задание 6.3
            Console.WriteLine("Домашнее задание 6.3: Средняя температура за год (Dictionary<TKey, TValue>)");
            TestHomework6_3();

            Console.ReadKey();
        }
    }
}

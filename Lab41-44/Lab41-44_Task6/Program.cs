using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab41_44_Task6
{
    /// <summary>
    /// Головний клас програми: створює магічні квадрати й перевіряє результат.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: виводить магічні квадрати 3 × 3 і 2 × 2 та виконує перевірки.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            MagicSquareGenerator generator = new MagicSquareGenerator();

            List<List<int>> square = generator.Generate(3);
            Console.WriteLine("Магічний квадрат 3 × 3:");
            Print(square);

            List<List<int>> small = generator.Generate(2);
            Console.WriteLine();
            Console.WriteLine("Магічний квадрат 2 × 2:");
            Print(small);

            Console.WriteLine();
            Check("Квадрат має розмір 3 × 3", HasSize(square, 3));
            Check("Усі числа квадрата від 1 до 5",
                square.All(row => row.All(number => number >= 1 && number <= 5)));
            Check("У квадраті 3 × 3 суми всіх рядків, стовпців і діагоналей однакові",
                HasSize(square, 3) && IsMagic(square));
            Check("Квадрат 2 × 2 має правильний розмір і теж магічний",
                HasSize(small, 2) && IsMagic(small));
            Check("Квадрати генеруються випадково, а не однакові щоразу",
                ProducesDifferentSquares(generator));
        }

        /// <summary>
        /// Виводить квадрат по рядках і суму першого рядка.
        /// </summary>
        /// <param name="square">Квадрат: список рядків.</param>
        private static void Print(List<List<int>> square)
        {
            foreach (List<int> row in square)
            {
                Console.WriteLine("  " + string.Join(" ", row));
            }

            Console.WriteLine($"  Сума кожного рядка, стовпця й діагоналі: {square[0].Sum()}");
        }

        /// <summary>
        /// Перевіряє, що квадрат має вказану кількість рядків і стовпців.
        /// </summary>
        /// <param name="square">Квадрат: список рядків.</param>
        /// <param name="size">Очікуваний розмір.</param>
        /// <returns><c>true</c>, якщо розмір правильний.</returns>
        private static bool HasSize(List<List<int>> square, int size)
        {
            return square.Count == size && square.All(row => row.Count == size);
        }

        /// <summary>
        /// Самостійно, без класів Splitter і Verifier, перевіряє, що квадрат магічний.
        /// </summary>
        /// <param name="square">Квадрат: список рядків.</param>
        /// <returns><c>true</c>, якщо суми всіх рядків, стовпців і діагоналей однакові.</returns>
        private static bool IsMagic(List<List<int>> square)
        {
            int size = square.Count;
            int expected = square[0].Sum();
            int diagonal = 0;
            int antiDiagonal = 0;

            for (int i = 0; i < size; i++)
            {
                int rowSum = 0;
                int columnSum = 0;

                for (int j = 0; j < size; j++)
                {
                    rowSum += square[i][j];
                    columnSum += square[j][i];
                }

                if (rowSum != expected || columnSum != expected)
                {
                    return false;
                }

                diagonal += square[i][i];
                antiDiagonal += square[i][size - 1 - i];
            }

            return diagonal == expected && antiDiagonal == expected;
        }

        /// <summary>
        /// Створює десять квадратів 2 × 2 і перевіряє, що серед них є різні.
        /// </summary>
        /// <param name="generator">Генератор магічних квадратів.</param>
        /// <returns><c>true</c>, якщо отримано хоча б два різні квадрати.</returns>
        private static bool ProducesDifferentSquares(MagicSquareGenerator generator)
        {
            HashSet<string> seen = new HashSet<string>();

            for (int i = 0; i < 10; i++)
            {
                List<List<int>> square = generator.Generate(2);
                seen.Add(string.Join(";", square.Select(row => string.Join(",", row))));
            }

            return seen.Count > 1;
        }

        /// <summary>
        /// Виводить результат однієї перевірки.
        /// </summary>
        /// <param name="title">Назва перевірки.</param>
        /// <param name="passed">Чи пройдено перевірку.</param>
        private static void Check(string title, bool passed)
        {
            Console.WriteLine(passed ? $"[ПРОЙДЕНО] {title}" : $"[НЕ ПРОЙДЕНО] {title}");
        }
    }
}

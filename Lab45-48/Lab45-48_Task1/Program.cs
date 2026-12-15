using System;
using System.Text;

namespace Lab45_48_Task1
{
    /// <summary>
    /// Головний клас програми: вводить у замки правильні й неправильні цифри та перевіряє статус.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: показує роботу трьох замків і виконує перевірки.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Замок із комбінацією 1 2 3 4 5, вводимо 1 2 3 4 5, потім 9:");
            CombinationLock goodLock = new CombinationLock(new[] { 1, 2, 3, 4, 5 });
            bool lockedAtStart = Show("початок", goodLock) == "LOCKED";
            bool goodTrace = EnterAll(goodLock, new[] { 1, 2, 3, 4, 5 },
                new[] { "1", "12", "123", "1234", "OPEN" });
            goodLock.EnterDigit(9);
            bool staysOpen = Show("ще цифра 9", goodLock) == "OPEN";

            Console.WriteLine();
            Console.WriteLine("Замок із комбінацією 1 2 3, вводимо 1 2 5, потім 3:");
            CombinationLock badLock = new CombinationLock(new[] { 1, 2, 3 });
            bool badTrace = EnterAll(badLock, new[] { 1, 2, 5 }, new[] { "1", "12", "ERROR" });
            badLock.EnterDigit(3);
            bool staysError = Show("ще цифра 3", badLock) == "ERROR";

            Console.WriteLine();
            Console.WriteLine("Замок із комбінацією 7 7, вводимо 1:");
            CombinationLock wrongFirst = new CombinationLock(new[] { 7, 7 });
            wrongFirst.EnterDigit(1);
            bool errorAtOnce = Show("введено 1", wrongFirst) == "ERROR";

            Console.WriteLine();
            Check("На початку статус LOCKED", lockedAtStart);
            Check("Правильні цифри по черзі: 1, 12, 123, 1234, OPEN", goodTrace);
            Check("Після OPEN нові цифри нічого не змінюють", staysOpen);
            Check("Неправильна третя цифра: 1, 12, ERROR", badTrace);
            Check("Після ERROR нові цифри нічого не змінюють", staysError);
            Check("Неправильна перша цифра одразу дає ERROR", errorAtOnce);
        }

        /// <summary>
        /// Вводить цифри по одній і порівнює статус після кожної з очікуваним.
        /// </summary>
        /// <param name="combinationLock">Замок.</param>
        /// <param name="digits">Цифри, які вводяться.</param>
        /// <param name="expected">Очікуваний статус після кожної цифри.</param>
        /// <returns><c>true</c>, якщо всі статуси збіглися.</returns>
        private static bool EnterAll(CombinationLock combinationLock, int[] digits, string[] expected)
        {
            bool allMatch = true;

            for (int i = 0; i < digits.Length; i++)
            {
                combinationLock.EnterDigit(digits[i]);
                string status = Show($"введено {digits[i]}", combinationLock);
                allMatch &= status == expected[i];
            }

            return allMatch;
        }

        /// <summary>
        /// Виводить поточний статус замка.
        /// </summary>
        /// <param name="label">Що щойно сталося.</param>
        /// <param name="combinationLock">Замок.</param>
        /// <returns>Поточний статус.</returns>
        private static string Show(string label, CombinationLock combinationLock)
        {
            Console.WriteLine($"  {label}: {combinationLock.Status}");
            return combinationLock.Status;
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

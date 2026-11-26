using System;
using System.Text;

namespace Lab41_44_Task5
{
    /// <summary>
    /// Головний клас програми: працює з квадратом як із прямокутником і перевіряє результат.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: виводить розміри й площу, змінює сторону квадрата й виконує перевірки.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Square square = new Square { Side = 11 };
            IRectangle rectangle = new SquareToRectangleAdapter(square);
            PrintRectangle(rectangle);

            Check("Ширина дорівнює стороні квадрата", rectangle.Width == 11);
            Check("Висота дорівнює стороні квадрата", rectangle.Height == 11);
            Check("Площа квадрата зі стороною 11 дорівнює 121", rectangle.Area() == 121);

            square.Side = 5;
            PrintRectangle(rectangle);

            Check("Після зміни сторони квадрата на 5 площа дорівнює 25", rectangle.Area() == 25);
        }

        /// <summary>
        /// Виводить розміри й площу прямокутника.
        /// </summary>
        /// <param name="rectangle">Прямокутник.</param>
        private static void PrintRectangle(IRectangle rectangle)
        {
            Console.WriteLine($"Прямокутник {rectangle.Width} × {rectangle.Height}, площа {rectangle.Area()}");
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

using System;
using System.Linq;
using System.Text;

namespace Lab41_44_Task2
{
    /// <summary>
    /// Головний клас програми: малює фігури різними способами й перевіряє результат.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: виводить опис малювання кожної фігури й виконує перевірки.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Shape[] shapes =
            {
                new Triangle(new VectorRenderer()),
                new Triangle(new RasterRenderer()),
                new Square(new VectorRenderer()),
                new Square(new RasterRenderer())
            };

            foreach (Shape shape in shapes)
            {
                Console.WriteLine(shape);
            }

            Console.WriteLine();
            Check("Векторний трикутник", shapes[0].ToString(), "Drawing Triangle as lines");
            Check("Растровий трикутник", shapes[1].ToString(), "Drawing Triangle as pixels");
            Check("Векторний квадрат", shapes[2].ToString(), "Drawing Square as lines");
            Check("Растровий квадрат", shapes[3].ToString(), "Drawing Square as pixels");
            Check("Немає окремих класів для кожної пари «фігура + спосіб малювання»",
                NoCombinationClasses());
        }

        /// <summary>
        /// Перевіряє, що серед нащадків <see cref="Shape"/> немає класів на зразок
        /// VectorSquare чи RasterTriangle.
        /// </summary>
        /// <returns><c>true</c>, якщо таких класів немає.</returns>
        private static bool NoCombinationClasses()
        {
            return !typeof(Shape).Assembly.GetTypes().Any(type =>
                type.IsSubclassOf(typeof(Shape))
                && (type.Name.StartsWith("Vector") || type.Name.StartsWith("Raster")));
        }

        /// <summary>
        /// Порівнює результат з очікуваним і виводить підсумок перевірки.
        /// </summary>
        /// <param name="title">Назва перевірки.</param>
        /// <param name="actual">Отриманий рядок.</param>
        /// <param name="expected">Очікуваний рядок.</param>
        private static void Check(string title, string actual, string expected)
        {
            Check(title, actual == expected);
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

using System;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace Lab45_48_Task2
{
    /// <summary>
    /// Головний клас програми: розв'язує квадратні рівняння двома способами й перевіряє результат.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: розв'язує рівняння, змінює спосіб обчислення дискримінанта й виконує перевірки.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            QuadraticEquationSolver solver = new QuadraticEquationSolver(new OrdinaryDiscriminantCalculator());
            Tuple<Complex, Complex> positive = solver.Solve(1, 10, 16);
            Tuple<Complex, Complex> negative = solver.Solve(1, 4, 5);
            Print("Звичайний дискримінант, x² + 10x + 16 = 0", positive);
            Print("Звичайний дискримінант, x² + 4x + 5 = 0", negative);

            solver.SetCalculator(new RealDiscriminantCalculator());
            Tuple<Complex, Complex> realNegative = solver.Solve(1, 4, 5);
            Tuple<Complex, Complex> realPositive = solver.Solve(1, 10, 16);
            Print("Дійсний дискримінант, x² + 4x + 5 = 0", realNegative);
            Print("Дійсний дискримінант, x² + 10x + 16 = 0", realPositive);

            Console.WriteLine();
            Check("Звичайний дискримінант для a = 1, b = 4, c = 5 дорівнює −4",
                new OrdinaryDiscriminantCalculator().CalculateDiscriminant(1, 4, 5) == -4);
            Check("Дійсний дискримінант для a = 1, b = 4, c = 5 дорівнює NaN",
                double.IsNaN(new RealDiscriminantCalculator().CalculateDiscriminant(1, 4, 5)));
            Check("x² + 10x + 16 = 0: спершу −2, потім −8",
                Near(positive.Item1, -2, 0) && Near(positive.Item2, -8, 0));
            Check("x² + 4x + 5 = 0: спершу −2 + 1i, потім −2 − 1i",
                Near(negative.Item1, -2, 1) && Near(negative.Item2, -2, -1));
            Check("Після заміни на дійсний дискримінант корені x² + 4x + 5 = 0 — NaN",
                IsNaN(realNegative.Item1) && IsNaN(realNegative.Item2));
            Check("З дійсним дискримінантом x² + 10x + 16 = 0 так само має корені −2 і −8",
                Near(realPositive.Item1, -2, 0) && Near(realPositive.Item2, -8, 0));
        }

        /// <summary>
        /// Виводить обидва корені рівняння.
        /// </summary>
        /// <param name="title">Опис рівняння.</param>
        /// <param name="roots">Пара коренів.</param>
        private static void Print(string title, Tuple<Complex, Complex> roots)
        {
            Console.WriteLine($"{title}: x1 = {Format(roots.Item1)}, x2 = {Format(roots.Item2)}");
        }

        /// <summary>
        /// Записує комплексне число у звичному вигляді, наприклад «-2 + 1i».
        /// </summary>
        /// <param name="number">Комплексне число.</param>
        /// <returns>Текстовий запис числа.</returns>
        private static string Format(Complex number)
        {
            if (IsNaN(number))
            {
                return "NaN";
            }

            string real = number.Real.ToString(CultureInfo.InvariantCulture);
            if (number.Imaginary == 0)
            {
                return real;
            }

            string sign = number.Imaginary < 0 ? "-" : "+";
            string imaginary = Math.Abs(number.Imaginary).ToString(CultureInfo.InvariantCulture);
            return $"{real} {sign} {imaginary}i";
        }

        /// <summary>
        /// Перевіряє, чи збігається комплексне число з очікуваним з дуже малою похибкою.
        /// </summary>
        /// <param name="number">Число, яке перевіряється.</param>
        /// <param name="real">Очікувана дійсна частина.</param>
        /// <param name="imaginary">Очікувана уявна частина.</param>
        /// <returns><c>true</c>, якщо числа збігаються.</returns>
        private static bool Near(Complex number, double real, double imaginary)
        {
            return Math.Abs(number.Real - real) < 1e-9 && Math.Abs(number.Imaginary - imaginary) < 1e-9;
        }

        /// <summary>
        /// Перевіряє, чи містить комплексне число значення NaN.
        /// </summary>
        /// <param name="number">Комплексне число.</param>
        /// <returns><c>true</c>, якщо дійсна чи уявна частина дорівнює NaN.</returns>
        private static bool IsNaN(Complex number)
        {
            return double.IsNaN(number.Real) || double.IsNaN(number.Imaginary);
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

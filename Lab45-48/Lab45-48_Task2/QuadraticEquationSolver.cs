using System;
using System.Numerics;

namespace Lab45_48_Task2
{
    /// <summary>
    /// Розв'язує квадратні рівняння ax² + bx + c = 0.
    /// </summary>
    public class QuadraticEquationSolver
    {
        /// <summary>
        /// Спосіб обчислення дискримінанта.
        /// </summary>
        private IDiscriminantCalculator _calculator;

        /// <summary>
        /// Створює розв'язувач із заданим способом обчислення дискримінанта.
        /// </summary>
        /// <param name="calculator">Спосіб обчислення дискримінанта.</param>
        public QuadraticEquationSolver(IDiscriminantCalculator calculator)
        {
            this._calculator = calculator;
        }

        // встановити калькулятор SetCalculator
        public void SetCalculator(IDiscriminantCalculator calculator)
        {
            _calculator = calculator;
        }

        /// <summary>
        /// Знаходить обидва корені рівняння.
        /// </summary>
        /// <param name="a">Коефіцієнт при x².</param>
        /// <param name="b">Коефіцієнт при x.</param>
        /// <param name="c">Вільний член.</param>
        /// <returns>Пара коренів: спершу з «+», потім з «−».</returns>
        public Tuple<Complex, Complex> Solve(double a, double b, double c)
        {
            Complex root = Complex.Sqrt(_calculator.CalculateDiscriminant(a, b, c));
            Complex result1 = (-b + root) / (2 * a);
            Complex result2 = (-b - root) / (2 * a);

            return Tuple.Create(result1, result2);
        }
    }
}
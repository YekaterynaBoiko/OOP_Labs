namespace Lab45_48_Task2
{
    /// <summary>
    /// Спосіб обчислення дискримінанта квадратного рівняння.
    /// </summary>
    public interface IDiscriminantCalculator
    {
        /// <summary>
        /// Обчислює дискримінант рівняння ax² + bx + c = 0.
        /// </summary>
        /// <param name="a">Коефіцієнт при x².</param>
        /// <param name="b">Коефіцієнт при x.</param>
        /// <param name="c">Вільний член.</param>
        /// <returns>Значення дискримінанта.</returns>
        double CalculateDiscriminant(double a, double b, double c);
    }
}

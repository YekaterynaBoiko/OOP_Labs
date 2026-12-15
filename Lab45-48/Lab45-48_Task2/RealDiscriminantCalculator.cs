namespace Lab45_48_Task2
{
    /// <summary>
    /// Дискримінант лише для дійсних коренів.
    /// </summary>
    public class RealDiscriminantCalculator : IDiscriminantCalculator
    {
        public double CalculateDiscriminant(double a, double b, double c)
        {
            double result = b * b - 4 * a * c;
            if (result >= 0)
                return result;

            else
                return double.NaN;
        }
    } 
}

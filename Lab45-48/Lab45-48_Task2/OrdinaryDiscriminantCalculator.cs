namespace Lab45_48_Task2
{
    /// <summary>
    /// Звичайний дискримінант: від'ємне значення повертається як є.
    /// </summary>
    public class OrdinaryDiscriminantCalculator : IDiscriminantCalculator
    {
        public double CalculateDiscriminant(double a, double b, double c) => b * b - 4 * a * c;
    }
}

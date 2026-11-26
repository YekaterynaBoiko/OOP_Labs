namespace Lab41_44_Task7
{
    /// <summary>
    /// Одне значення.
    /// </summary>
    public class SingleValue : IValueContainer
    {
        /// <summary>
        /// Значення.
        /// </summary>
        public int Value;
        public int Sum() => Value;

        public SingleValue(int value)
        {
            Value = value;
        }
    }
}
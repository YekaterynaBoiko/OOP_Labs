using System.Collections.Generic;

namespace Lab41_44_Task6
{
    /// <summary>
    /// Створює магічні квадрати.
    /// </summary>
    public class MagicSquareGenerator
    {
        private readonly Generator _generator = new();
        private readonly Splitter _splitter = new();
        private readonly Verifier _verifier = new();
        
        /// <summary>
        /// Повертає магічний квадрат указаного розміру.
        /// </summary>
        /// <param name="size">Кількість рядків і стовпців.</param>
        /// <returns>Магічний квадрат: список рядків.</returns>
        public List<List<int>> Generate(int size)
        {
            List<List<int>> arrays;

            do
            {
                arrays = new List<List<int>>();

                for (int i = 0; i < size; i++)
                {
                    arrays.Add(_generator.Generate(size));
                }
            }

            while (!_verifier.Verify(_splitter.Split(arrays)));
            return arrays;
        }
    }
}
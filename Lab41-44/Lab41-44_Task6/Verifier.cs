using System.Collections.Generic;
using System.Linq;

namespace Lab41_44_Task6
{
    /// <summary>
    /// Перевіряє, чи однакові суми в усіх переданих списках чисел.
    /// </summary>
    public class Verifier
    {
        /// <summary>
        /// Перевіряє, що сума чисел у кожному списку однакова.
        /// </summary>
        /// <param name="array">Списки чисел.</param>
        /// <returns><c>true</c>, якщо всі суми однакові; <c>false</c> для порожнього набору.</returns>
        public bool Verify(List<List<int>> array)
        {
            if (!array.Any()) return false;

            var expected = array.First().Sum();

            return array.All(t => t.Sum() == expected);
        }
    }
}

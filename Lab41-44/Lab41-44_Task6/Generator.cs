using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab41_44_Task6
{
    /// <summary>
    /// Генерує списки випадкових чисел від 1 до 5.
    /// </summary>
    public class Generator
    {
        /// <summary>
        /// Генератор випадкових чисел, спільний для всіх об'єктів класу.
        /// </summary>
        private static readonly Random random = new Random();

        /// <summary>
        /// Повертає список випадкових чисел від 1 до 5.
        /// </summary>
        /// <param name="count">Кількість чисел у списку.</param>
        /// <returns>Список випадкових чисел.</returns>
        public List<int> Generate(int count)
        {
            return Enumerable.Range(0, count)
              .Select(_ => random.Next(1, 6))
              .ToList();
        }
    }
}
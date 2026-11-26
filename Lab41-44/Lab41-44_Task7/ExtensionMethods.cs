using System.Collections.Generic;

namespace Lab41_44_Task7
{
    /// <summary>
    /// Методи розширення для контейнерів зі значеннями.
    /// </summary>
    public static class ExtensionMethods
    {
        /// <summary>
        /// Підсумовує всі значення в усіх контейнерах списку.
        /// </summary>
        /// <param name="containers">Список контейнерів.</param>
        /// <returns>Сума всіх значень.</returns>
        public static int Sum(this List<IValueContainer> containers)
        {
            int result = 0;
            foreach (var c in containers)
                result += c.Sum();

            return result;
        }
    }
}

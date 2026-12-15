using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Lab45_48_Task8
{
    /// <summary>
    /// Головний клас програми: готує три піци й перевіряє кроки приготування.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Справжній вивід на екран.
        /// </summary>
        private static TextWriter screen;

        /// <summary>
        /// Те, що вивела піца під час останнього приготування.
        /// </summary>
        private static StringWriter heard;

        /// <summary>
        /// Точка входу: готує кожну піцу й порівнює її кроки з рецептом.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            screen = Console.Out;

            Margherita margherita = new Margherita();
            Pepperoni pepperoni = new Pepperoni();
            VeganPizza vegan = new VeganPizza();

            Listen();
            margherita.Cook();
            bool margheritaOk = Cooked("Маргарита").SequenceEqual(new[]
            {
                "Розкачуємо тісто", "Додаємо томатний соус", "Викладаємо помідори й базилік",
                "Посипаємо сиром", "Запікаємо 10 хвилин", "Нарізаємо на 8 шматків",
            });

            Listen();
            pepperoni.Cook();
            bool pepperoniOk = Cooked("Пепероні").SequenceEqual(new[]
            {
                "Розкачуємо тісто", "Додаємо томатний соус", "Викладаємо пепероні",
                "Посипаємо сиром", "Запікаємо 10 хвилин", "Нарізаємо на 8 шматків",
            });

            Listen();
            vegan.Cook();
            bool veganOk = Cooked("Веганська").SequenceEqual(new[]
            {
                "Розкачуємо тісто", "Додаємо соус песто", "Викладаємо овочі",
                "Запікаємо 10 хвилин", "Нарізаємо на 8 шматків",
            });

            Console.WriteLine();
            Check("Маргарита готується в правильному порядку", margheritaOk);
            Check("Пепероні готується в правильному порядку", pepperoniOk);
            Check("Веганська піца без сиру, але нарізана на 8 шматків", veganOk);
            Check("Порядок приготування описано в одному місці", RecipeInOnePlace());
        }

        /// <summary>
        /// Починає перехоплювати те, що піца виводить на екран.
        /// </summary>
        private static void Listen()
        {
            heard = new StringWriter();
            Console.SetOut(heard);
        }

        /// <summary>
        /// Повертає вивід на екран, показує кроки приготування піци й повертає їх.
        /// </summary>
        /// <param name="name">Назва піци.</param>
        /// <returns>Кроки приготування в тому порядку, в якому їх виконала піца.</returns>
        private static string[] Cooked(string name)
        {
            Console.SetOut(screen);
            string[] steps = heard.ToString()
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine($"--- {name} ---");
            foreach (string step in steps)
            {
                Console.WriteLine(step);
            }
            return steps;
        }

        /// <summary>
        /// Перевіряє, що рецепт не скопійовано в кожну піцу окремо.
        /// </summary>
        /// <returns><c>true</c>, якщо жодна піца не має власного Cook().</returns>
        private static bool RecipeInOnePlace()
        {
            Type[] pizzas = { typeof(Margherita), typeof(Pepperoni), typeof(VeganPizza) };
            Type common = pizzas[0].BaseType;
            BindingFlags own = BindingFlags.Public | BindingFlags.Instance
                | BindingFlags.DeclaredOnly;
            return common != typeof(object)
                && pizzas.All(pizza => pizza.BaseType == common)
                && pizzas.All(pizza => pizza.GetMethod("Cook", own) == null);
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

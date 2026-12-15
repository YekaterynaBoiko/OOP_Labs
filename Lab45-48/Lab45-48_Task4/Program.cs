using System;
using System.Linq;
using System.Text;

namespace Lab45_48_Task4
{
    /// <summary>
    /// Головний клас програми: випускає щурів у гру, прибирає їх і перевіряє атаку.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: змінює кількість щурів і після кожного кроку перевіряє їхню атаку.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Game game = new Game();

            Rat first = new Rat(game);
            bool one = Show("З'явився перший щур", first) && first.Attack == 1;

            Rat second = new Rat(game);
            bool two = Show("З'явився другий щур", first, second) && AllAttack(2, first, second);

            Rat third = new Rat(game);
            bool three = Show("З'явився третій щур", first, second, third)
                && AllAttack(3, first, second, third);

            second.Dispose();
            bool afterDeath = Show("Другий щур загинув", first, third)
                && AllAttack(2, first, third);

            bool insideUsing;
            using (Rat fourth = new Rat(game))
            {
                insideUsing = Show("У блоці using з'явився четвертий щур", first, third, fourth)
                    && AllAttack(3, first, third, fourth);
            }

            bool afterUsing = Show("Блок using завершився, четвертий щур загинув", first, third)
                && AllAttack(2, first, third);

            Game otherGame = new Game();
            Rat loner = new Rat(otherGame);
            bool separateGames = Show("В іншій грі з'явився свій щур", loner)
                && loner.Attack == 1 && AllAttack(2, first, third);

            first.Dispose();
            bool lastOne = Show("Перший щур загинув, лишився один", third) && third.Attack == 1;

            Console.WriteLine();
            Check("Один щур: атака 1", one);
            Check("Два щури: атака кожного 2", two);
            Check("Три щури: атака кожного 3", three);
            Check("Після загибелі одного щура атака решти 2", afterDeath);
            Check("Щур у блоці using: атака кожного 3", insideUsing);
            Check("Після виходу з блоку using атака знову 2", afterUsing);
            Check("Щури різних ігор не впливають одне на одного", separateGames);
            Check("Останній щур у грі: атака 1", lastOne);
        }

        /// <summary>
        /// Виводить атаку вказаних щурів.
        /// </summary>
        /// <param name="title">Що щойно сталося.</param>
        /// <param name="rats">Щури, атаку яких треба показати.</param>
        /// <returns>Завжди <c>true</c>, щоб виклик можна було поєднувати з перевіркою.</returns>
        private static bool Show(string title, params Rat[] rats)
        {
            string attacks = string.Join(", ", rats.Select(rat => rat.Attack));
            Console.WriteLine($"{title}: атака {attacks}");
            return true;
        }

        /// <summary>
        /// Перевіряє, що всі вказані щури мають однакову очікувану атаку.
        /// </summary>
        /// <param name="expected">Очікувана атака.</param>
        /// <param name="rats">Щури.</param>
        /// <returns><c>true</c>, якщо атака кожного щура дорівнює очікуваній.</returns>
        private static bool AllAttack(int expected, params Rat[] rats)
        {
            return rats.All(rat => rat.Attack == expected);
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

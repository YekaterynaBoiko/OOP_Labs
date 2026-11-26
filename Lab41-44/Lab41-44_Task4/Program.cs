using System;
using System.Linq;
using System.Text;

namespace Lab41_44_Task4
{
    /// <summary>
    /// Головний клас програми: створює істот і перевіряє їхні здібності в різному віці.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: виводить здібності істот і виконує перевірки.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Lizard lizard = new Lizard();
            Lizard wingedLizard = new WingedLizard(new Lizard());
            Lizard fireLizard = new FireLizard(new Lizard());

            Lizard dragon = new Lizard();
            dragon = new WingedLizard(dragon);
            dragon = new FireLizard(dragon);

            Lizard[] creatures = { lizard, wingedLizard, fireLizard, dragon };
            foreach (Lizard creature in creatures)
            {
                creature.Age = 5;
            }

            Console.WriteLine($"Ящірка, 5 років: {lizard.Act()}");
            Console.WriteLine($"Крилата ящірка, 5 років: {wingedLizard.Act()}");
            Console.WriteLine($"Вогняна ящірка, 5 років: {fireLizard.Act()}");
            Console.WriteLine($"Дракон, 5 років: {dragon.Act()}");

            Console.WriteLine();
            Check("Ящірка у 5 років", lizard.Act() == "crawling");
            Check("Крилата ящірка у 5 років", wingedLizard.Act() == "crawling, flying");
            Check("Вогняна ящірка у 5 років", fireLizard.Act() == "crawling, breathing fire");
            Check("Дракон у 5 років", dragon.Act() == "crawling, flying, breathing fire");

            dragon.Age = 1;
            Check("Дракон у 1 рік",
                dragon.Act() == "too young to crawl, flying, breathing fire");

            dragon.Age = 12;
            Check("Дракон у 12 років",
                dragon.Act() == "crawling, too old to fly, breathing fire");

            Check("Для кожної комбінації здібностей не потрібен окремий клас",
                NoCombinationClasses());
        }

        /// <summary>
        /// Перевіряє, що серед нащадків <see cref="Lizard"/> немає класів,
        /// які жорстко задають певну комбінацію здібностей.
        /// </summary>
        /// <returns><c>true</c>, якщо таких класів немає.</returns>
        private static bool NoCombinationClasses()
        {
            return typeof(Lizard).Assembly.GetTypes()
                .Where(type => type.IsSubclassOf(typeof(Lizard)) && !type.IsAbstract)
                .All(TakesLizard);
        }

        /// <summary>
        /// Перевіряє, чи приймає клас у конструкторі іншу істоту.
        /// </summary>
        /// <param name="type">Клас, що перевіряється.</param>
        /// <returns><c>true</c>, якщо такий конструктор є.</returns>
        private static bool TakesLizard(Type type)
        {
            return type.GetConstructors()
                .Any(constructor => constructor.GetParameters()
                    .Any(parameter => parameter.ParameterType == typeof(Lizard)));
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

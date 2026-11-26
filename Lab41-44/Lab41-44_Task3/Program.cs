using System;
using System.Text;

namespace Lab41_44_Task3
{
    /// <summary>
    /// Головний клас програми: перевіряє дії людини в різному віці.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: змінює вік людини й перевіряє, які дії їй дозволено.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Person person = new Person { Age = 10 };
            ResponsiblePerson responsible = new ResponsiblePerson(person);

            Show(responsible);
            Check("10 років: пити не можна", responsible.Drink() == "too young");
            Check("10 років: кермувати не можна", responsible.Drive() == "too young");
            Check("10 років: пити за кермом — dead", responsible.DrinkAndDrive() == "dead");

            responsible.Age = 16;
            Show(responsible);
            Check("16 років: кермувати можна, пити ще ні",
                responsible.Drive() == "driving" && responsible.Drink() == "too young");

            responsible.Age = 18;
            Show(responsible);
            Check("18 років: можна і пити, і кермувати",
                responsible.Drink() == "drinking" && responsible.Drive() == "driving");
            Check("18 років: пити за кермом — однаково dead", responsible.DrinkAndDrive() == "dead");
            Check("Вік змінюється в самого об'єкта Person", person.Age == 18);
        }

        /// <summary>
        /// Виводить результати всіх дій для поточного віку.
        /// </summary>
        /// <param name="responsible">Відповідальна людина.</param>
        private static void Show(ResponsiblePerson responsible)
        {
            Console.WriteLine($"Вік {responsible.Age}: Drink -> {responsible.Drink()}, "
                + $"Drive -> {responsible.Drive()}, DrinkAndDrive -> {responsible.DrinkAndDrive()}");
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

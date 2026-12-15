using System;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Lab45_48_Task3
{
    /// <summary>
    /// Головний клас програми: проводить розмову в груповому чаті й перевіряє, хто що отримав.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: учасники приєднуються до чату, листуються, а потім виконуються перевірки.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            ChatRoom chat = new ChatRoom();

            Person ivan = new Person("Іван");
            Person olena = new Person("Олена");

            // Знайомимо Івана й Олену між собою та повідомляємо Івана про Олену.
            chat.Join(ivan);
            chat.Join(olena);
            
            //ivan.Receive("Чат", "Олена приєднується до чату");

            ivan.Say("Всім привіт!");
            olena.Say("О, привіт, Іване!");

            Person stepan = new Person("Степан");
            chat.Join(stepan);

            stepan.Say("Привіт усім!");
            olena.PrivateMessage("Степан", "Рада, що ти з нами!");

            Console.WriteLine();
            Check("Іван отримав: про Олену, від Олени, про Степана, від Степана",
                LogIs(ivan,
                    "Чат: Олена приєднується до чату",
                    "Олена: О, привіт, Іване!",
                    "Чат: Степан приєднується до чату",
                    "Степан: Привіт усім!"));
            Check("Олена отримала: від Івана, про Степана, від Степана",
                LogIs(olena,
                    "Іван: Всім привіт!",
                    "Чат: Степан приєднується до чату",
                    "Степан: Привіт усім!"));
            Check("Степан отримав особисте повідомлення від Олени",
                LogIs(stepan, "Олена: Рада, що ти з нами!"));
            Check("Учасники чату не зберігають посилань одне на одного",
                !KnowsOtherPeople());
        }

        /// <summary>
        /// Перевіряє, що учасник отримав саме ці повідомлення в такому порядку.
        /// </summary>
        /// <param name="person">Учасник.</param>
        /// <param name="expected">Очікувані повідомлення.</param>
        /// <returns><c>true</c>, якщо журнал учасника збігається з очікуваним.</returns>
        private static bool LogIs(Person person, params string[] expected)
        {
            return person.ChatLog.SequenceEqual(expected);
        }

        /// <summary>
        /// Перевіряє, чи є в класі <see cref="Person"/> поля, що посилаються на інших учасників.
        /// </summary>
        /// <returns><c>true</c>, якщо такі поля є.</returns>
        private static bool KnowsOtherPeople()
        {
            FieldInfo[] fields = typeof(Person).GetFields(
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            return fields.Any(field => MentionsPerson(field.FieldType));
        }

        /// <summary>
        /// Перевіряє, чи є тип учасником або колекцією учасників.
        /// </summary>
        /// <param name="type">Тип поля.</param>
        /// <returns><c>true</c>, якщо тип пов'язаний з <see cref="Person"/>.</returns>
        private static bool MentionsPerson(Type type)
        {
            return type == typeof(Person)
                || (type.IsArray && type.GetElementType() == typeof(Person))
                || (type.IsGenericType && type.GetGenericArguments().Contains(typeof(Person)));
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

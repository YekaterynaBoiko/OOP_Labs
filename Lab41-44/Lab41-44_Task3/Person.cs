using System;

namespace Lab41_44_Task3
{
    /// <summary>
    /// Людина, яка може пити й кермувати автомобілем.
    /// </summary>
    public class Person : IPerson
    {
        /// <summary>
        /// Вік людини в роках.
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// Людина п'є алкоголь.
        /// </summary>
        /// <returns>Опис дії.</returns>
        public string Drink()
        {
            return "drinking";
        }

        /// <summary>
        /// Людина кермує автомобілем.
        /// </summary>
        /// <returns>Опис дії.</returns>
        public string Drive()
        {
            return "driving";
        }

        /// <summary>
        /// Людина кермує автомобілем напідпитку.
        /// </summary>
        /// <returns>Опис дії.</returns>
        public string DrinkAndDrive()
        {
            return "driving while drunk";
        }
    }
}

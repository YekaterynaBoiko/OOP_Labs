using System;

namespace Lab41_44_Task3
{
    /// <summary>
    /// Відповідальна людина: перед кожною дією зважає на свій вік.
    /// </summary>
    public class ResponsiblePerson : IPerson
    {
        private readonly IPerson _person;

        /// <summary>
        /// Створює відповідальну людину на основі звичайної.
        /// </summary>
        /// <param name="person">Людина, від імені якої виконуються дії.</param>
        public ResponsiblePerson(IPerson person)
        {
            _person = person;
        }

        /// <summary>
        /// Вік людини в роках.
        /// </summary>
        public int Age
        {
            get => _person.Age;
            set => _person.Age = value;
        }

        public string Drink()
        {
            if (Age >= 18)
                return _person.Drink();

            return "too young";
        }

        public string Drive()
        {
            if (Age >= 16)
                return _person.Drive();

            return "too young";
        }

        public string DrinkAndDrive() => "dead";
    }
}
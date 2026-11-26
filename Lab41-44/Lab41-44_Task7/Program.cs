using System;
using System.Collections.Generic;
using System.Text;

namespace Lab41_44_Task7
{
    /// <summary>
    /// Головний клас програми: складає контейнери зі значеннями й перевіряє суми.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: створює окремі значення та вкладені набори й виконує перевірки.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            SingleValue eleven = new SingleValue(11);

            ManyValues numbers = new ManyValues();
            numbers.Add(new SingleValue(22));
            numbers.Add(new SingleValue(33));

            ManyValues nested = new ManyValues();
            nested.Add(new SingleValue(4));
            nested.Add(numbers);

            ManyValues deep = new ManyValues();
            ManyValues middle = new ManyValues();
            ManyValues inner = new ManyValues();
            inner.Add(new SingleValue(7));
            middle.Add(inner);
            deep.Add(middle);

            ManyValues empty = new ManyValues();

            List<IValueContainer> all = new List<IValueContainer> { eleven, numbers, nested };

            Console.WriteLine($"Одне значення 11: {SumOf(eleven)}");
            Console.WriteLine($"Набір із 22 і 33: {SumOf(numbers)}");
            Console.WriteLine($"Набір із 4 і набору (22, 33): {SumOf(nested)}");
            Console.WriteLine($"Три вкладені набори з числом 7 усередині: {SumOf(deep)}");
            Console.WriteLine($"Порожній набір: {SumOf(empty)}");
            Console.WriteLine($"Увесь список (11, набір 22 і 33, вкладений набір): {all.Sum()}");

            Console.WriteLine();
            Check("Одне значення: 11", SumOf(eleven) == 11);
            Check("Набір 22 і 33: 55", SumOf(numbers) == 55);
            Check("Набір усередині набору: 4 + (22 + 33) = 59", SumOf(nested) == 59);
            Check("Три рівні вкладеності: 7", SumOf(deep) == 7);
            Check("Порожній набір: 0", SumOf(empty) == 0);
            Check("Увесь список: 11 + 55 + 59 = 125", all.Sum() == 125);
        }

        /// <summary>
        /// Рахує суму одного контейнера за допомогою методу розширення Sum().
        /// </summary>
        /// <param name="container">Контейнер.</param>
        /// <returns>Сума всіх значень контейнера.</returns>
        private static int SumOf(IValueContainer container)
        {
            return new List<IValueContainer> { container }.Sum();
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

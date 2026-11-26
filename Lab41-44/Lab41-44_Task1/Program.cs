using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab41_44_Task1
{
    /// <summary>
    /// Головний клас програми: складає речення й документ і перевіряє результат.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: виводить речення, рахує об'єкти стилю в документі й виконує перевірки.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Sentence sentence = new Sentence();
            AddNotice(sentence);
            Console.WriteLine(sentence);

            Sentence document = new Sentence();
            for (int i = 0; i < 600; i++)
            {
                AddNotice(document);
            }

            int styleObjects = CountStyleObjects(document);
            Console.WriteLine($"Документ: {document.Words.Count} слів, об'єктів стилю: {styleObjects}");

            Console.WriteLine();
            Check("Речення виводиться правильно",
                sentence.ToString() == "**Увага** звіт _здати_ до П'ЯТНИЦІ");
            Check("Слова з однаковим форматуванням посилаються на один об'єкт стилю",
                ReferenceEquals(sentence.Words[1].Style, sentence.Words[3].Style));
            Check("У документі з 3000 слів лише 4 об'єкти стилю",
                styleObjects == 4);
        }

        /// <summary>
        /// Додає до речення оголошення з п'яти слів із різним форматуванням.
        /// </summary>
        /// <param name="target">Речення, до якого додаються слова.</param>
        private static void AddNotice(Sentence target)
        {
            target.AddWord("Увага", bold: true, italic: false, capitalize: false);
            target.AddWord("звіт", bold: false, italic: false, capitalize: false);
            target.AddWord("здати", bold: false, italic: true, capitalize: false);
            target.AddWord("до", bold: false, italic: false, capitalize: false);
            target.AddWord("п'ятниці", bold: false, italic: false, capitalize: true);
        }

        /// <summary>
        /// Рахує, скільки різних об'єктів стилю використовують слова речення.
        /// Однаковими вважаються лише посилання на той самий об'єкт.
        /// </summary>
        /// <param name="target">Речення.</param>
        /// <returns>Кількість різних об'єктів стилю.</returns>
        private static int CountStyleObjects(Sentence target)
        {
            IEnumerable<WordStyle> styles = target.Words.Select(word => word.Style);
            return styles.Distinct(ReferenceEqualityComparer.Instance).Count();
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
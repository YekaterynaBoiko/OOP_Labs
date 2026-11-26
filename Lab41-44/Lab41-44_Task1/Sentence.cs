using System.Collections.Generic;
using System.Text;

namespace Lab41_44_Task1
{
    /// <summary>
    /// Речення текстового редактора, що складається з відформатованих слів.
    /// </summary>
    public class Sentence
    {
        /// <summary>
        /// Слова речення в порядку додавання.
        /// </summary>
        private readonly List<Word> words = new List<Word>(); 

        /// <summary>
        /// Слова речення, доступні лише для читання.
        /// </summary>
        public IReadOnlyList<Word> Words
        {
            get { return words; }
        }

        /// <summary>
        /// Додає слово з указаним форматуванням у кінець речення.
        /// </summary>
        /// <param name="text">Текст слова.</param>
        /// <param name="bold">Напівжирний шрифт.</param>
        /// <param name="italic">Курсив.</param>
        /// <param name="capitalize">Великі літери.</param>
        public void AddWord(string text, bool bold, bool italic, bool capitalize)
        {
            WordStyle style = WordStyleFactory.GetStyle(bold, italic, capitalize);
            words.Add(new Word(text, style));
        }

        /// <summary>
        /// Дописує все речення до тексту, розділяючи слова пробілами.
        /// </summary>
        /// <param name="output">Текст, до якого дописується речення.</param>
        public void Render(StringBuilder output)
        {
            for (int i = 0; i < words.Count; i++)
            {
                if (i > 0)
                {
                    output.Append(' ');
                }

                words[i].Render(output);
            }
        }

        /// <summary>
        /// Повертає відформатоване речення.
        /// </summary>
        /// <returns>Текст речення в розмітці Markdown.</returns>
        public override string ToString()
        {
            StringBuilder output = new StringBuilder();
            Render(output);
            return output.ToString();
        }
    }
}

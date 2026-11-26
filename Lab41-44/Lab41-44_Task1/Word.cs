using System.Text;

namespace Lab41_44_Task1
{
    /// <summary>
    /// Слово в реченні: його текст і форматування.
    /// </summary>
    public class Word
    {
        /// <summary>
        /// Текст слова.
        /// </summary>
        public string Text { get; }

        /// <summary>
        /// Форматування слова.
        /// </summary>
        public WordStyle Style { get; }

        /// <summary>
        /// Створює слово з указаним текстом і форматуванням.
        /// </summary>
        /// <param name="text">Текст слова.</param>
        /// <param name="style">Форматування слова.</param>
        public Word(string text, WordStyle style)
        {
            Text = text;
            Style = style;
        }

        /// <summary>
        /// Дописує відформатоване слово до тексту.
        /// </summary>
        /// <param name="output">Текст, до якого дописується слово.</param>
        public void Render(StringBuilder output)
        {
            Style.Render(output, Text);
        }
    }
}

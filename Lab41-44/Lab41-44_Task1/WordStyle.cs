using System.Text;

namespace Lab41_44_Task1
{
    /// <summary>
    /// Форматування слова: напівжирний шрифт, курсив і великі літери.
    /// Виводиться в розмітці Markdown: **напівжирний**, _курсив_.
    /// </summary>
    public class WordStyle
    {
        /// <summary>
        /// Чи виводиться слово напівжирним шрифтом.
        /// </summary>
        public bool Bold { get; }

        /// <summary>
        /// Чи виводиться слово курсивом.
        /// </summary>
        public bool Italic { get; }

        /// <summary>
        /// Чи виводиться слово великими літерами.
        /// </summary>
        public bool Capitalize { get; }

        /// <summary>
        /// Створює форматування з указаними ознаками.
        /// </summary>
        /// <param name="bold">Напівжирний шрифт.</param>
        /// <param name="italic">Курсив.</param>
        /// <param name="capitalize">Великі літери.</param>
        public WordStyle(bool bold, bool italic, bool capitalize)
        {
            Bold = bold;
            Italic = italic;
            Capitalize = capitalize;
        }

        /// <summary>
        /// Дописує слово з цим форматуванням до тексту.
        /// </summary>
        /// <param name="output">Текст, до якого дописується слово.</param>
        /// <param name="text">Саме слово.</param>
        public void Render(StringBuilder output, string text)
        {
            string result = Capitalize ? text.ToUpperInvariant() : text;

            if (Italic)
            {
                result = $"_{result}_";
            }

            if (Bold)
            {
                result = $"**{result}**";
            }

            output.Append(result);
        }
    }
}

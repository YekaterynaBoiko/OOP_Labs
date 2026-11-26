using Lab41_44_Task1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab41_44_Task1
{
    public class WordStyleFactory
    {
        private static readonly List<WordStyle> _wordStyles = [];

        public static WordStyle GetStyle(bool bold, bool italic, bool capitalize)
        {
            foreach (WordStyle wordStyle in _wordStyles)
            {
                if (wordStyle.Bold == bold && wordStyle.Italic == italic &&
                    wordStyle.Capitalize == capitalize)
                return wordStyle;
            }

            WordStyle result = new WordStyle(bold, italic, capitalize);
            _wordStyles.Add(result);

            return result;
        }
    }
}
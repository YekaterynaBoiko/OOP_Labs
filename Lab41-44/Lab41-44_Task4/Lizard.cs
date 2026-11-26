namespace Lab41_44_Task4
{
    /// <summary>
    /// Ящірка — базова істота гри. Уміє повзати, коли їй більше року.
    /// </summary>
    public class Lizard
    {
        /// <summary>
        /// Вік істоти в роках.
        /// </summary>
        public virtual int Age { get; set; }

        /// <summary>
        /// Повертає перелік того, що істота вміє робити у своєму віці.
        /// </summary>
        /// <returns>Здібності через кому.</returns>
        public virtual string Act()
        {
            return Age > 1 ? "crawling" : "too young to crawl";
        }
    }
}

namespace Lab45_48_Task5
{
    /// <summary>
    /// Фото користувача. Справжнє фото важке, але тут від нього лишилися тільки два налаштування.
    /// </summary>
    public class UserPhoto
    {
        /// <summary>
        /// Контраст.
        /// </summary>
        public int Contrast { get; set; } = 0;

        /// <summary>
        /// Теплота кольорів.
        /// </summary>
        public int Warmth { get; set; } = 0;
    }
}

namespace Lab41_44_Task5
{
    /// <summary>
    /// Методи розширення для прямокутників.
    /// </summary>
    public static class ExtensionMethods
    {
        /// <summary>
        /// Обчислює площу прямокутника.
        /// </summary>
        /// <param name="rc">Прямокутник.</param>
        /// <returns>Добуток ширини на висоту.</returns>
        public static int Area(this IRectangle rc)
        {
            return rc.Width * rc.Height;
        }
    }
}

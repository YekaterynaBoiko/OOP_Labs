namespace Lab41_44_Task5
{
    /// <summary>
    /// Дає змогу працювати з квадратом як із прямокутником.
    /// </summary>
    public class SquareToRectangleAdapter : IRectangle
    {
        private readonly Square _square; // обгорнутий обєкт
        /// <summary>
        /// Створює прямокутник на основі квадрата.
        /// </summary>
        /// <param name="square">Квадрат.</param>
        public SquareToRectangleAdapter(Square square)
        {
            _square = square;
        }

        public int Width => _square.Side;
        public int Height => _square.Side;
    }
}
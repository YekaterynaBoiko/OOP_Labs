using System;

namespace Lab45_48_Task4
{
    /// <summary>
    /// Щур: з'являється в грі в конструкторі й гине в методі Dispose().
    /// </summary>
    public class Rat : IDisposable, IObserver
    {
        /// <summary>
        /// Шкода, яку завдає щур.
        /// </summary>
        public int Attack = 1;

        private readonly Game _game;

        /// <summary>
        /// Створює щура, який одразу з'являється в указаній грі.
        /// </summary>
        /// <param name="game">Гра, у якій з'являється щур.</param>
        public Rat(Game game)
        {
            _game = game;
            _game.AddObserver(this);
        }

        /// <summary>
        /// Щур гине й виходить із гри.
        /// </summary>
        public void Dispose()
        {
            _game.RemoveObserver(this);
        }

        public void Update(int newAttack)
        {
            Attack = newAttack;
        }
    }
}

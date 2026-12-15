using System.Collections.Generic;

namespace Lab45_48_Task7
{
    /// <summary>
    /// Історія кошика: дає змогу скасувати останню дію.
    /// </summary>
    public class CartHistory
    {
        private readonly Stack<ShoppingCart.Memento> _history = new Stack<ShoppingCart.Memento>();

        /// <summary>
        /// Запам'ятовує, що зараз лежить у кошику.
        /// </summary>
        /// <param name="cart">Кошик.</param>
        public void Save(ShoppingCart cart)
        {
            _history.Push(cart.SaveState());
        }

        /// <summary>
        /// Повертає кошик до останнього запам'ятованого вмісту.
        /// </summary>
        /// <param name="cart">Кошик.</param>
        public void Undo(ShoppingCart cart)
        {
            if (_history.Count == 0)
                return;

            ShoppingCart.Memento memento = _history.Pop();
            cart.RestoreState(memento);
        }
    }
}

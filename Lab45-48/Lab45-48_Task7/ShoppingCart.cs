using System.Collections.Generic;
using System.Linq;
using static Lab45_48_Task7.ShoppingCart;

namespace Lab45_48_Task7
{
    /// <summary>
    /// Кошик покупок: список товарів і загальна сума.
    /// </summary>
    public class ShoppingCart
    {
        // Ці поля відкриті лише для того, щоб історія могла їх запам'ятати й повернути.

        /// <summary>
        /// Товари в кошику.
        /// </summary>
        private List<Product> _items = new List<Product>();
        private decimal _total;

        public sealed class Memento
        {
            private readonly List<Product> _items;
            private readonly decimal _total;

            internal Memento(List<Product> items, decimal total)
            {
                _items = new List<Product>(items);
                _total = total;
            }

            internal void Restore(ShoppingCart cart)
            {
                cart._items = new List<Product>(_items);
                cart._total = _total;
            }
        }

        public Memento SaveState() => new Memento(_items, _total);

        public void RestoreState(Memento memento)
        {
            memento.Restore(this);
        }

        /// <summary>
        /// Додає товар у кошик.
        /// </summary>
        /// <param name="name">Назва товару.</param>
        /// <param name="price">Ціна товару в гривнях.</param>
        public void Add(string name, decimal price)
        {
            _items.Add(new Product(name, price));
            _total += price;
        }

        /// <summary>
        /// Видаляє товар з кошика за назвою.
        /// </summary>
        /// <param name="name">Назва товару.</param>
        public void Remove(string name)
        {
            Product product = _items.Find(item => item.Name == name);
            if (product != null)
            {
                _items.Remove(product);
                _total -= product.Price;
            }
        }

        /// <summary>
        /// Прибирає з кошика всі товари.
        /// </summary>
        public void Clear()
        {
            _items.Clear();
            _total = 0;
        }

        /// <summary>
        /// Описує вміст кошика, наприклад «[Молоко, Хліб] разом 67 грн».
        /// </summary>
        /// <returns>Назви товарів і загальна сума.</returns>
        public override string ToString()
        {
            return $"[{string.Join(", ", _items.Select(item => item.Name))}] разом {_total} грн";
        }
    }
}

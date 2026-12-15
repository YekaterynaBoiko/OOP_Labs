using System;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Lab45_48_Task7
{
    /// <summary>
    /// Головний клас програми: змінює кошик, скасовує дії й перевіряє результат.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: додає, видаляє й очищає товари, скасовує дії та перевіряє кошик.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            ShoppingCart cart = new ShoppingCart();
            CartHistory history = new CartHistory();

            // Перед кожною дією кошик запам'ятовується, щоб цю дію можна було скасувати.
            history.Save(cart);
            cart.Add("Молоко", 42);
            history.Save(cart);
            cart.Add("Хліб", 25);
            history.Save(cart);
            cart.Add("Сир", 120);
            bool added = Show("Додали молоко, хліб і сир", cart,
                "[Молоко, Хліб, Сир] разом 187 грн");

            history.Undo(cart);
            bool undoAdd = Show("Скасували додавання сиру", cart, "[Молоко, Хліб] разом 67 грн");

            history.Save(cart);
            cart.Remove("Хліб");
            Show("Видалили хліб", cart, "[Молоко] разом 42 грн");
            history.Undo(cart);
            bool undoRemove = Show("Скасували видалення хліба", cart,
                "[Молоко, Хліб] разом 67 грн");

            history.Save(cart);
            cart.Clear();
            Show("Очистили кошик", cart, "[] разом 0 грн");
            history.Undo(cart);
            bool undoClear = Show("Скасували очищення", cart, "[Молоко, Хліб] разом 67 грн");

            history.Undo(cart);
            bool undoBread = Show("Скасували додавання хліба", cart, "[Молоко] разом 42 грн");
            history.Undo(cart);
            bool undoMilk = Show("Скасували додавання молока", cart, "[] разом 0 грн");

            history.Undo(cart);
            bool emptyHistory = Show("Спробували скасувати, коли вже нічого", cart,
                "[] разом 0 грн");

            Console.WriteLine();
            Check("Додавання товарів рахує суму", added);
            Check("Скасування додавання прибирає останній товар", undoAdd);
            Check("Скасування видалення повертає товар", undoRemove);
            Check("Скасування очищення повертає всі товари", undoClear);
            Check("Кілька скасувань поспіль повертають кошик до початку", undoBread && undoMilk);
            Check("Зайве скасування нічого не змінює", emptyHistory);
            Check("Кошик не відкриває своїх полів назовні", CartHidesFields());
            Check("Збережений стан кошика закритий від інших класів", SavedStateIsClosed());
        }

        /// <summary>
        /// Виводить вміст кошика й порівнює його з очікуваним.
        /// </summary>
        /// <param name="title">Що щойно сталося.</param>
        /// <param name="cart">Кошик.</param>
        /// <param name="expected">Очікуваний вміст кошика.</param>
        /// <returns><c>true</c>, якщо вміст кошика збігається з очікуваним.</returns>
        private static bool Show(string title, ShoppingCart cart, string expected)
        {
            string state = cart.ToString();
            Console.WriteLine($"{title}: {state}");
            return state == expected;
        }

        /// <summary>
        /// Перевіряє, що кошик не має публічних полів і публічних сетерів.
        /// </summary>
        /// <returns><c>true</c>, якщо змінити кошик можна лише через його методи.</returns>
        private static bool CartHidesFields()
        {
            BindingFlags open = BindingFlags.Public | BindingFlags.Instance;
            Type type = typeof(ShoppingCart);
            return type.GetFields(open).Length == 0
                && type.GetProperties(open).All(p => p.SetMethod == null || !p.SetMethod.IsPublic);
        }

        /// <summary>
        /// Перевіряє все, що повертають методи кошика: ззовні в цьому не має бути
        /// жодного публічного поля, властивості чи методу.
        /// </summary>
        /// <returns><c>true</c>, якщо ззовні не видно, що саме зберіг кошик.</returns>
        private static bool SavedStateIsClosed()
        {
            BindingFlags open = BindingFlags.Public | BindingFlags.Instance
                | BindingFlags.DeclaredOnly;
            foreach (MethodInfo method in typeof(ShoppingCart).GetMethods(open))
            {
                Type result = method.ReturnType;
                if (method.IsSpecialName || result.Assembly != typeof(ShoppingCart).Assembly
                    || result == typeof(ShoppingCart) || result == typeof(Product))
                {
                    continue;
                }

                if (result.GetFields(open).Length > 0 || result.GetProperties(open).Length > 0
                    || result.GetMethods(open).Length > 0)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Виводить результат однієї перевірки.
        /// </summary>
        /// <param name="title">Назва перевірки.</param>
        /// <param name="passed">Чи пройдено перевірку.</param>
        private static void Check(string title, bool passed)
        {
            Console.WriteLine(passed ? $"[ПРОЙДЕНО] {title}" : $"[НЕ ПРОЙДЕНО] {title}");
        }
    }
}

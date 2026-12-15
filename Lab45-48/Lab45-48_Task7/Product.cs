namespace Lab45_48_Task7
{
    /// <summary>
    /// Товар з онлайн-магазину продуктів.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Назва товару.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Ціна товару в гривнях.
        /// </summary>
        public decimal Price { get; }

        /// <summary>
        /// Створює товар.
        /// </summary>
        /// <param name="name">Назва товару.</param>
        /// <param name="price">Ціна товару в гривнях.</param>
        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}

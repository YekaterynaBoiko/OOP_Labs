using System;

namespace Lab45_48_Task8
{
    /// <summary>
    /// Веганська піца: з овочами й без сиру.
    /// </summary>
    public class VeganPizza : Pizza
    {
        public override void AddSauce() => Console.WriteLine("Додаємо соус песто");

        public override void AddToppings() => Console.WriteLine("Викладаємо овочі");

        public override bool HasCheese() => false;
    }
}
using System;

namespace Lab45_48_Task8
{
    /// <summary>
    /// Піца «Пепероні».
    /// </summary>
    public class Pepperoni : Pizza
    {
        public override void AddSauce()
        {
            Console.WriteLine("Додаємо томатний соус");
        }

        public override void AddToppings()
        {
            Console.WriteLine("Викладаємо пепероні");
        }
    }
}
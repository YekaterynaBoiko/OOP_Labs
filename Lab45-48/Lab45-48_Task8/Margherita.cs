using System;

namespace Lab45_48_Task8
{
    /// <summary>
    /// Піца «Маргарита».
    /// </summary>
    public class Margherita : Pizza
    {
        public override void AddSauce()
        {
            Console.WriteLine("Додаємо томатний соус");
        }

        public override void AddToppings()
        {
            Console.WriteLine("Викладаємо помідори й базилік");
        }
    }
}
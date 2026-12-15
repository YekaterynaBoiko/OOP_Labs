using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task8
{
    public abstract class Pizza
    {
        public void Cook()
        {
            Make();
            AddSauce();
            AddToppings();

            if (HasCheese())
                AddCheese();

            Back();
            Cut();
        }

        public void Make() => Console.WriteLine("Розкачуємо тісто");
        public void Back() => Console.WriteLine("Запікаємо 10 хвилин");
        public void Cut() => Console.WriteLine("Нарізаємо на 8 шматків");
        public void AddCheese() => Console.WriteLine("Посипаємо сиром");

        public abstract void AddSauce();
        public abstract void AddToppings();
        public virtual bool HasCheese() => true;
    }
}

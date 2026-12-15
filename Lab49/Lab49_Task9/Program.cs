using System;

class Program
{
    public static decimal Total(List<decimal> prices, Func<decimal, decimal> discount)
        => prices.Sum(price => discount(price));

    public static void Main()
    {
        List<decimal> prices = new List<decimal>
        {
            100, 800, 1500, 1750, 2000
        };

        Func<decimal, decimal> noDiscount = price => price;
        Func<decimal, decimal> discount10 = price => price * 0.9m;
        Func<decimal, decimal> discount20 = price =>
        {
            if (price > 1000)
                return price * 0.8m;
            else
                return price;
        };

        Console.WriteLine($"Без знижки: {Total(prices, noDiscount)}" +
            $"\nЗнижка 10%: {Total(prices, discount10)}" +
            $"\nЗнижка 20%: {Total(prices, discount20)}");
    }
}
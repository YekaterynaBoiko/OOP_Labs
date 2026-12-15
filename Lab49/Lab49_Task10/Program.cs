using System;

record Product(int Id, string Name, string Category,
               decimal Price, int Stock);


public class Program
{
    public static void Main()
    {
        var products = new List<Product>
        {
            new(1, "Ноутбук Alpha 15", "Ноутбуки", 24999m, 5),
            new(2, "Мишка бездротова", "Аксесуари", 799m, 40),
            new(3, "Монітор 27 дюймів", "Монітори", 8499m, 0),
            new(4, "Ноутбук Beta 14", "Ноутбуки", 18999m, 3),
            new(5, "Клавіатура механічна", "Аксесуари", 2299m, 12),
            new(6, "Монітор 24 дюйми", "Монітори", 5299m, 7),
            new(7, "Килимок для мишки", "Аксесуари", 349m, 0),
            new(8, "Ноутбук Gamma 13", "Ноутбуки", 45999m, 2),
        };

        var product = products.Single(p => p.Id == 3);
        Console.WriteLine("а) " + product.Name);


        var laptop20000 = products
            .FirstOrDefault(p => p.Category == "Ноутбуки" && p.Price < 20000);
        var laptop15000 = products
            .FirstOrDefault(p => p.Category == "Ноутбуки" && p.Price < 15000);
        Console.WriteLine("б) До 20000: " + (laptop20000?.Name ?? "немає в наявності"));
        Console.WriteLine("   До 15000: " + (laptop15000?.Name ?? "немає в наявності"));

        bool outOfStock = products.Any(p => p.Stock == 0);
        bool allExpensive = products.All(p => p.Price > 500);
        Console.WriteLine("в) Є товари без залишку: " + (outOfStock ? "так" : "ні"));
        Console.WriteLine("   Усі дорожчі за 500 грн: " + (allExpensive ? "так" : "ні"));

        int accessoriesCount = products.Count(p => p.Category == "Аксесуари");
        decimal totalValue = products.Sum(p => p.Price * p.Stock);
        decimal averagePrice = products.Average(p => p.Price);
        Console.WriteLine("г) Кількість аксесуарів: " + accessoriesCount);
        Console.WriteLine("   Вартість усього складу: " + totalValue + " грн");
        Console.WriteLine("   Середня ціна: " + averagePrice.ToString("F2") + " грн");

        var cheapest = products.MinBy(p => p.Price);
        var mostExpensive = products.MaxBy(p => p.Price);
        Console.WriteLine("д) Найдешевший товар: " + cheapest?.Name);
        Console.WriteLine("   Найдорожчий товар: " + mostExpensive?.Name);


        var cheapestTablet = products
            .Where(p => p.Category == "Планшети")
            .MinBy(p => p.Price);
        Console.WriteLine("е) " + (cheapestTablet?.Name ?? "немає товарів цієї категорії"));
    }
}
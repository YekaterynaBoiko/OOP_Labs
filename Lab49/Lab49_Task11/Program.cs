using System;
using System.Linq;
using System.Collections.Generic;

public record Product(int Id, string Name, string Category,
               decimal Price, int Stock);

public record Order(int Id, int[] ProductIds);

public class Program
{
    public static List<Product> GetPage(List<Product> products, int page, int pageSize)
    {
        return products.OrderBy(p => p.Name)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();
    }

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

        var orders = new List<Order>
        {
            new(101, [2, 5]),
            new(102, [1, 2, 7]),
            new(103, [2, 4]),
        };

        Console.WriteLine("а) Товари за категоріями:");

        var sortedProducts = products
            .OrderBy(p => p.Category)
            .ThenByDescending(p => p.Price);

        sortedProducts.ToList().ForEach(p =>
            Console.WriteLine($"{p.Category} - {p.Name} - {p.Price} грн"));


        Console.WriteLine("\nб) Сторінки каталогу:");

        int pageSize = 3;

        Enumerable.Range(1, 3).Append(10).ToList().ForEach(page =>
        {
            Console.WriteLine($"Сторінка {page}:");

            GetPage(products, page, pageSize).ForEach(p =>
                Console.WriteLine(p.Name));
        });

        Console.WriteLine("\nв) Категорії:");

        var categories = products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c);

        categories.ToList().ForEach(c => Console.WriteLine(c));

        Console.WriteLine("\nг) Статистика категорій:");

        var categoryStats = products
            .GroupBy(p => p.Category)
            .Select(g => new
            {
                Category = g.Key,
                Count = g.Count(),
                MinPrice = g.Min(p => p.Price),
                TotalStock = g.Sum(p => p.Stock)
            })
            .OrderByDescending(g => g.Count)
            .ThenBy(g => g.Category);

        categoryStats.ToList().ForEach(g =>
            Console.WriteLine(
                $"{g.Category}: товарів - {g.Count}, " +
                $"мінімальна ціна - {g.MinPrice} грн, " +
                $"на складі - {g.TotalStock}"));


        Console.WriteLine("\nд) Пошук товарів за Id:");

        var productDictionary = products.ToDictionary(p => p.Id);

        if (productDictionary.TryGetValue(2, out var product2))
            Console.WriteLine(product2.Name);
        else
            Console.WriteLine("Товар не знайдено");

        if (productDictionary.TryGetValue(42, out var product42))
            Console.WriteLine(product42.Name);
        else
            Console.WriteLine("Товар з Id = 42 не знайдено");


        Console.WriteLine("\nе) Аналіз замовлень:");

        var purchasedIds = orders
            .SelectMany(o => o.ProductIds)
            .ToList();

        var purchasedProducts = products
            .Where(p => purchasedIds.Contains(p.Id))
            .OrderBy(p => p.Name);

        Console.WriteLine("Купували хоча б раз:");

        purchasedProducts.ToList().ForEach(p =>
            Console.WriteLine(p.Name));

        var notPurchased = products
            .Where(p => !purchasedIds.Contains(p.Id))
            .OrderBy(p => p.Name);

        Console.WriteLine("Жодного разу не купували:");

        notPurchased.ToList().ForEach(p =>
            Console.WriteLine(p.Name));


        var popularProduct = purchasedIds
            .GroupBy(id => id)
            .Select(g => new
            {
                ProductId = g.Key,
                OrderCount = g.Count()
            })
            .OrderByDescending(g => g.OrderCount)
            .FirstOrDefault();

        if (popularProduct != null)
        {
            var popular = productDictionary[popularProduct.ProductId];

            Console.WriteLine(
                $"Найпопулярніший товар: {popular.Name}, " +
                $"кількість замовлень: {popularProduct.OrderCount}");
        }
    }
}
using System;

delegate int Operation(int a, int b);

class Program
{
    public static int Calculate(int a, int b, Operation operation) => operation(a, b);

    public static void Main()
    {
        Console.WriteLine($"Додавання: {Calculate(10, 5, (a, b) => a + b)}");
        Console.WriteLine($"\nВіднімання: {Calculate(10, 5, (a, b) => a - b)}");
        Console.WriteLine($"\nМноження: {Calculate(10, 5, (a, b) => a * b)}");
        Console.WriteLine($"\nДілення: {Calculate(10, 5, (a, b) =>
        {
            if (b == 0)
                return 0;

            return a / b;
        })}");
    }
}

using System;

class Program
{
    public static void Main()
    {
        Action greet = () => Console.WriteLine("Привіт!");

        greet();
        greet();
        greet();

        Func<int> roll = () => new Random().Next(1, 7);
        for (int i = 0; i < 5; i++)
            Console.WriteLine(roll());
    }
}
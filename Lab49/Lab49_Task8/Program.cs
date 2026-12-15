using System;

class Program
{
    public static void Repeat(int times, Action<int> doSomething)
    {
        for (int i = 1; i <= times; i++)
            doSomething(i);
    }

    public static void Main()
    {
        Repeat(5, i => Console.WriteLine(i));
    }
}
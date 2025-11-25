using System;

class Program
{
    static void Main(string[] args)
    {
        int a, b, c;
        Console.WriteLine("a:");
        a = int.Parse(Console.ReadLine());
        Console.WriteLine("b:");
        b = int.Parse(Console.ReadLine());
        Console.WriteLine("c:");
        c = int.Parse(Console.ReadLine());
        if (a >= b && a >= c)
        {
            Console.WriteLine("a: " + a);
        }
        else if (b >= a && b >= c)
        {
            Console.WriteLine("b: " + b);
        }
        else
        {
            Console.WriteLine("c: " + c);
        }
    }
}
using System;

class Program
{
    static void Main(string[] args)
    {
        double a, b, c;
        double product;
        Console.WriteLine("a:");
        a = double.Parse(Console.ReadLine());
        Console.WriteLine("b:");
        b = double.Parse(Console.ReadLine());
        Console.WriteLine("c:");
        c = double.Parse(Console.ReadLine());

        product = a * b * c;

        if (product > 0)
        {
            Console.WriteLine("+");
        }
        else if (product < 0)
        {
            Console.WriteLine("-");
        }
        else
        {
            Console.WriteLine("0");
        }
    }
}
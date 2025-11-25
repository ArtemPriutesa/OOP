using System;

class Program
{
    static void Main(string[] args)
    {
        int a, b, h;
        double area;
        Console.WriteLine("a:");
        a = int.Parse(Console.ReadLine());
        Console.WriteLine("b: ");
        b = int.Parse(Console.ReadLine());
        Console.WriteLine("h: ");
        h = int.Parse(Console.ReadLine());

        area = ((a + b) / 2) * h;

        Console.WriteLine("area: " + area);
    }
}
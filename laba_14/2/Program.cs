using System;

class Program
{
    static void Main()
    {
        Action<string> printSir = name => Console.WriteLine("Sir " + name);
        
        string[] input = Console.ReadLine()!
            .Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            
        foreach (var name in input)
        {
            printSir(name);
        }
    }
}
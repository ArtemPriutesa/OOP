using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Func<int[], int> minFunc = numbers => numbers.Min();
        
        int[] inputNumbers = Console.ReadLine()!
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();

        Console.WriteLine(minFunc(inputNumbers));
    }
}
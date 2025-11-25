using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> numbers = Console.ReadLine()!
                            .Split()
                            .Select(int.Parse)
                            .ToList();
        int divider = int.Parse(Console.ReadLine()!);

        Predicate<int> isNotDivisible = n => n % divider != 0;
        
        numbers = numbers.Where(n => isNotDivisible(n)).ToList();
        
        numbers.Reverse();

        Console.WriteLine(string.Join(" ", numbers));
    }
}
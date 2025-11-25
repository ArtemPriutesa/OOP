using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] bounds = Console.ReadLine()! 
                        .Split()
                        .Select(int.Parse)
                        .ToArray();
        int start = bounds[0];
        int end = bounds[1];
        
        string command = Console.ReadLine()!; 

        Predicate<int> predicate;
        if (command == "odd") 
            predicate = n => n % 2 != 0;
        else 
            predicate = n => n % 2 == 0;

        List<int> result = new List<int>();
        
        for (int i = start; i <= end; i++)
        {
            if (predicate(i))
            {
                result.Add(i);
            }
        }

        Console.WriteLine(string.Join(" ", result));
    }
}
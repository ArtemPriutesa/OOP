using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        int rangeEnd = int.Parse(Console.ReadLine()!);
        
        int[] dividers = Console.ReadLine()!
                        .Split()
                        .Select(int.Parse)
                        .Distinct()
                        .ToArray();

        List<int> result = new List<int>();

        for (int num = 1; num <= rangeEnd; num++)
        {
            bool isDivisibleByAll = true;
            foreach (var div in dividers)
            {
                if (num % div != 0)
                {
                    isDivisibleByAll = false;
                    break;
                }
            }

            if (isDivisibleByAll)
            {
                result.Add(num);
            }
        }

        Console.WriteLine(string.Join(" ", result));
    }
}
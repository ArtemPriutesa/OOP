using System;
using System.Linq;

class Program
{
    static void Main()
    {
       
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine();
            return;
        }

        int[] arr = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                         .Select(int.Parse)
                         .ToArray();

        if (arr.Length == 0)
        {
            Console.WriteLine();
            return;
        }

        int start = 0, len = 1;
        int bestStart = 0, bestLen = 1;

        for (int pos = 1; pos < arr.Length; pos++)
        {
            if (arr[pos] == arr[pos - 1])
            {
                len++;
            }
            else
            {
                start = pos;
                len = 1;
            }
            if (len > bestLen)
            {
                bestLen = len;
                bestStart = start;
            }
        }
        for (int i = bestStart; i < bestStart + bestLen; i++)
        {
            Console.Write(arr[i]);
            if (i < bestStart + bestLen - 1)
                Console.Write(" ");
        }
        Console.WriteLine();
    }
}   
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть числа через пробіл:");
        int[] arr = Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();
        int maxLen = 1, maxStart = 0;
        int currLen = 1, currStart = 0;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > arr[i - 1])
            {
                currLen++;
            }
            else
            {
                currLen = 1;
                currStart = i;
            }

            if (currLen > maxLen)
            {
                maxLen = currLen;
                maxStart = currStart;
            }
        }
        for (int i = maxStart; i < maxStart + maxLen; i++)
        {
            Console.Write(arr[i]);
            if (i < maxStart + maxLen - 1)
                Console.Write(" ");
        }
        Console.WriteLine();
    }
}
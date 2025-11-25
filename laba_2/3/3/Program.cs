using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть масив цілих чисел (довжина кратна 4):");
        var input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Введення порожнє.");
            return;
        }

        int[] arr;
        try
        {
            arr = input.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                       .Select(int.Parse)
                       .ToArray();
        }
        catch
        {
            Console.WriteLine("Введення містить некоректні значення.");
            return;
        }

        if (arr.Length % 4 != 0 || arr.Length == 0)
        {
            Console.WriteLine("Довжина масиву має бути додатньою та кратною 4.");
            return;
        }

        int k = arr.Length / 4;

        // верхній рядок: перші k у зворотному + останні k у зворотному
        var firstRow = arr.Take(k).Reverse()
                          .Concat(arr.Skip(3 * k).Take(k).Reverse())
                          .ToArray();

        // нижній рядок: середні 2k
        var secondRow = arr.Skip(k).Take(2 * k).ToArray();

        // сума
        var result = firstRow.Zip(secondRow, (a, b) => a + b);

        Console.WriteLine(string.Join(" ", result));
    }
}

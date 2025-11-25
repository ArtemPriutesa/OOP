using System;

class Program
{
    static void Main()
    {
        var input = Console.ReadLine()!.Split();
        ushort result = 0, maxCount = 0;

        for (int i = 0; i < input.Length; i++)
        {
            ushort num = ushort.Parse(input[i]);
            ushort count = 1;
            for (int j = i + 1; j < input.Length; j++)
                if (input[j] == input[i]) count++;

            if (count > maxCount)
            {
                maxCount = count;
                result = num;
            }
        }

        Console.WriteLine(result);
    }
}
using System;
using System.Linq;
class Program
{
    static void Main()
    {
        int lengthLimit = int.Parse(Console.ReadLine()!);
        string[] names = Console.ReadLine()!
                        .Split();

        Predicate<string> checkLength = name => name.Length <= lengthLimit;

        foreach (var name in names)
        {
            if (checkLength(name))
            {
                Console.WriteLine(name);
            }
        }
    }
}
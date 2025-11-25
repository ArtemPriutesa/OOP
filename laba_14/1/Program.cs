using System;

class Program
{
    static void Main()
    {
        Action<string> print = message => Console.WriteLine(message);
        
        string[] input = Console.ReadLine()!
                        .Split();
        
        foreach (var word in input)
        {
            print(word);
        }
    }
}
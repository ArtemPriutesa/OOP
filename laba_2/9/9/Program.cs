using System;

class Program
{
    static void Main()
    {
        char[] alphabet = "abcdefghijklmnopqrstuvwxyz".ToCharArray();
        string input = Console.ReadLine();
        foreach (char ch in input)
        {
            int index = Array.IndexOf(alphabet, ch);
            Console.WriteLine($"{ch} -> {index}");
        }
    }
}
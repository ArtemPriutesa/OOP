using System;

class Program
{
    static void Main(string[] args)
    {
        int n;
        bool result;
        Console.WriteLine("n:");
        n = int.Parse(Console.ReadLine());

        result = (n % 9 == 0) || (n % 11 == 0) || (n % 13 == 0);

        Console.WriteLine(result);
    }
}
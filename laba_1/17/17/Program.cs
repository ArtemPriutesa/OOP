using System;

class Program
{
    static void Main(string[] args)
    {
        
        int n;
        long factorial = 1;
        Console.WriteLine("n:");
        if (!int.TryParse(Console.ReadLine(), out n) || n < 0)
        {
            Console.WriteLine("(");
            return;
        }
        for (int i = 2; i <= n; i++)
        {
            factorial = factorial * i;
        }

        // 5. Print the result to the console.
        Console.WriteLine("The factorial of " + n + " is: " + factorial);
    }
}
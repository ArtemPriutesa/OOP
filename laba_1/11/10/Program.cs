using System;

class Program
{
    static void Main(string[] args)
    { 
        int number;
        int n;
        int nDigit;
        Console.WriteLine("number:");
        number = int.Parse(Console.ReadLine());

        Console.WriteLine("n:");
        n = int.Parse(Console.ReadLine());

      
        if (n > 0 && number >= Math.Pow(10, n - 1))
        {  
            nDigit = (int)(number / Math.Pow(10, n - 1)) % 10;     
            Console.WriteLine(nDigit);
        }
        else
        {
            Console.WriteLine("-");
        }
    }
}
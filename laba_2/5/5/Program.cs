using System;

class Program
{ 
    static string LexicographicalMin(char[] arr1, char[] arr2)
    {
        int minLength = Math.Min(arr1.Length, arr2.Length);
        for (int i = 0; i < minLength; i++)
        {
            if (arr1[i] < arr2[i])
                return new string(arr1);
            if (arr1[i] > arr2[i])
                return new string(arr2);
        }
        if (arr1.Length < arr2.Length)
            return new string(arr1);
        if (arr1.Length > arr2.Length)
            return new string(arr2);
        return new string(arr1);
    }

    static void Main()
    {
        string line1 = Console.ReadLine();
        string line2 = Console.ReadLine();

        char[] arr1 = line1.Replace(" ", "").ToCharArray();
        char[] arr2 = line2.Replace(" ", "").ToCharArray();
        Console.WriteLine(LexicographicalMin(arr1, arr2));
    }
}
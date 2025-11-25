using System;

class Program
{
    // Два масиви слів для порівняння
    static string[] arr = { "hi", "php", "java", "csharp", "sql", "html", "css", "js" };
    static string[] arr2 = { "hi", "php", "java", "js", "softuni", "nakov", "java", "learn" };

    static void Main()
    {
        //довжина спільного початку та кінця
        int leftCommon = CommonStart(arr, arr2);
        int rightCommon = CommonEnd(arr, arr2);

        // Виводимо результат
        if (leftCommon == 0 && rightCommon == 0)
        {
            Console.WriteLine("Немає спільних слів зліва та справа");
        }
        else if (leftCommon >= rightCommon)
        {
            Console.WriteLine($"Найбільший спільний кінець є ліворуч: {string.Join(" ", arr, 0, leftCommon)}");
        }
        else
        {
            Console.WriteLine($"Найбільший спільний кінець є праворуч: {string.Join(" ", arr, arr.Length - rightCommon, rightCommon)}");
        }

        static int CommonStart(string[] a, string[] b)
        {
            int count = 0;
            int minLen = Math.Min(a.Length, b.Length);
            for (int i = 0; i < minLen && a[i] == b[i]; i++)
                count++;
            return count;
        }
        static int CommonEnd(string[] a, string[] b)
        {
            int count = 0;
            int minLen = Math.Min(a.Length, b.Length);
            for (int i = 0; i < minLen; i++)
            {

                if (a[a.Length - 1 - i] == b[b.Length - 1 - i])
                    count++;
                else
                    break;
            }
            return count;
        }
    }
}
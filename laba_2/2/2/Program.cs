using System;
class Program
{
    static void Main()
    {
        int[] arr, sum;
        int k;
        Console.WriteLine("n: ");
        int n = Convert.ToInt32(Console.ReadLine());
        arr = new int[n];
        sum = new int[n];
        Console.WriteLine("k: ");
        k = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"Введіть {n} чисел через пробіл:");
        string[] arrInput = Console.ReadLine().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (arrInput.Length != n)
        {
            Console.WriteLine("Кількість введених чисел не відповідає n.");
            return;
        }
        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(arrInput[i], out arr[i]))
            {
                Console.WriteLine($"Невірний формат числа: {arrInput[i]}");
                return;
            }
            sum[i] = 0;
        }

        for (int j = 0; j < k; j++)
        {
            if (j % 2 == 0)
            {
                for (int i = 0; i < n; i++)
                {
                    sum[i] = sum[i] + arr[i];
                }
            }
            else
            {
                for (int i = n - 1; i >= 0; i--)
                {
                    sum[i] = sum[i] + arr[i];
                }
            }
        }
        Console.WriteLine("sum: ");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine(" " + sum[i]);
        }
        Console.WriteLine("Натисніть будь-яку клавішу");
        Console.ReadKey();
    }
}
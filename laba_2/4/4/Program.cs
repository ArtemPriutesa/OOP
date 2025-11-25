using System;

class Program
    {
        static void Main()
        {
            Console.Write("Введіть n: ");
        //якщо число правильне і більше або дорівнює 2
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 2)
            {
            //Ініціалізація масиву для простих чилел
                bool[] primes = new bool[n + 1];
            //Заповнення масиву true
            Array.Fill(primes, true);
            //1 та 0 не прості числа
                primes[0] = primes[1] = false;
            //основний сикл решета Ератосфена
            for (int p = 2; p * p <= n; p++)
                {
                    if (primes[p])
                    {

                        for (int multiple = p * p; multiple <= n; multiple += p)
                            primes[multiple] = false;
                    }
                }
           
                for (int i = 2; i <= n; i++)
                {
                    if (primes[i])
                        Console.Write(i + " ");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Некоректне число. Введіть ціле число n ≥ 2.");
            }
        }
    }

namespace AnimalFarm
{
    using System;
    using AnimalFarm.Models;

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string name = Console.ReadLine();
                if (!int.TryParse(Console.ReadLine(), out int age))
                {

                    return;
                }


                Chicken chicken = new Chicken(name, age);
                Console.WriteLine(
                    "Chicken {0} (age {1}) can produce {2} eggs per day.",
                    chicken.Name,
                    chicken.Age,
                    chicken.ProductPerDay);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadLine();
        }
    }
}
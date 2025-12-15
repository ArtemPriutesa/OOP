using System;
using P03_SalesDatabase.Data;

namespace P03_SalesDatabase
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SalesContext())
            {
                context.Database.EnsureCreated();
                Console.WriteLine("База даних SalesDB створена успішно!");
            }
        }
    }
}
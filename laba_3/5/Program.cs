using System;
using System.Collections.Generic;
using System.Globalization;

class Car
{
    public string Model { get; set; }//модель
    public double FuelAmount { get; set; }//кількість палива
    public double FuelConsumptionPerKm { get; set; }//витрата на км
    public int DistanceTraveled { get; set; }//пройдено км
    //конструктор
    public Car(string model, double fuelAmount, double fuelConsumptionPerKm)
    {
        Model = model;
        FuelAmount = fuelAmount;
        FuelConsumptionPerKm = fuelConsumptionPerKm;
        DistanceTraveled = 0;
    }
    public void Drive(int distance)
    {
        double neededFuel = distance * FuelConsumptionPerKm;
        if (FuelAmount >= neededFuel)
        {
            FuelAmount -= neededFuel;
            DistanceTraveled += distance;
        }
        else
        {
            Console.WriteLine("Insufficient fuel for the drive");//якщо не вистачає палива
        }
    }
    public void Print()
    {
        Console.WriteLine($"{Model} {FuelAmount:f2} {DistanceTraveled}");
    }
}

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine()!);
        var cars = new Dictionary<string, Car>();//створення словника для зберігання автомобілів
        // зчитування автомобілів
        for (int i = 0; i < n; i++)
        {
            var parts = Console.ReadLine()!.Split();
            string model = parts[0];
            double fuelAmount = double.Parse(parts[1], CultureInfo.InvariantCulture);
            double fuelConsumption = double.Parse(parts[2], CultureInfo.InvariantCulture);

            cars[model] = new Car(model, fuelAmount, fuelConsumption);
        }
        // Обробка команд
        string command;
        while ((command = Console.ReadLine()!) != "End")
        {
            var parts = command.Split();
            string action = parts[0];
            if (action == "Drive")
            {
                string model = parts[1];
                int distance = int.Parse(parts[2]);
                cars[model].Drive(distance);
            }
        }
        // вивід результату
        foreach (var car in cars.Values)
        {
            car.Print();
        }
        Console.ReadLine();
    }
}

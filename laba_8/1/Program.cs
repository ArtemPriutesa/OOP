using System;
using System.Globalization;
using System.Threading;


public abstract class Vehicle
    {
        protected double fuelQuantity;
        protected double fuelConsumptionPerKm;

        public Vehicle(double fuelQuantity, double fuelConsumptionPerKm)
        {
            this.fuelQuantity = fuelQuantity;
            this.fuelConsumptionPerKm = fuelConsumptionPerKm;
        }
        public void Drive(double distance)
        {
            double neededFuel = distance * this.fuelConsumptionPerKm;

            if (this.fuelQuantity >= neededFuel)
            {
                this.fuelQuantity -= neededFuel;
               
                Console.WriteLine($"{this.GetType().Name} travelled {distance} km");
            }
            else
            {
                Console.WriteLine($"{this.GetType().Name} needs refueling");
            }
        }

        public abstract void Refuel(double liters);

        public override string ToString()
        {
            return $"{this.GetType().Name}: {this.fuelQuantity:F2}";
        }
    }
    public class Car : Vehicle
    {
        private const double AcConsumptionIncrease = 0.9;

        public Car(double fuelQuantity, double fuelConsumptionPerKm)
            : base(fuelQuantity, fuelConsumptionPerKm + AcConsumptionIncrease)
        {
        }

        public override void Refuel(double liters)
        {
            this.fuelQuantity += liters;
        }
    }
    public class Truck : Vehicle
    {
        private const double AcConsumptionIncrease = 1.6;
        private const double RefuelEfficiency = 0.95;
        public Truck(double fuelQuantity, double fuelConsumptionPerKm)
            : base(fuelQuantity, fuelConsumptionPerKm + AcConsumptionIncrease)
        {
        }
        public override void Refuel(double liters)
        {
            this.fuelQuantity += liters * RefuelEfficiency;
        }
    }
    public class Program
    {
        public static void Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            string[] carInfo = Console.ReadLine()!.Split();
            Vehicle car = new Car(double.Parse(carInfo[1]), double.Parse(carInfo[2]));

            string[] truckInfo = Console.ReadLine()!.Split();
            Vehicle truck = new Truck(double.Parse(truckInfo[1]), double.Parse(truckInfo[2]));
            
            int n = int.Parse(Console.ReadLine()!);
            
            for (int i = 0; i < n; i++)
            {
                string[] commandParts = Console.ReadLine()!.Split();
                string command = commandParts[0];
                string vehicleType = commandParts[1];
                double value = double.Parse(commandParts[2]);

                if (command == "Drive")
                {
                    if (vehicleType == "Car")
                    {
                        car.Drive(value);
                    }
                    else if (vehicleType == "Truck")
                    {
                        truck.Drive(value);
                    }
                }
                else if (command == "Refuel")
                {
                    if (vehicleType == "Car")
                    {
                        car.Refuel(value);
                    }
                    else if (vehicleType == "Truck")
                    {
                        truck.Refuel(value);
                    }
                }
            }
     
            Console.WriteLine(car);
            Console.WriteLine(truck);
        }
    }

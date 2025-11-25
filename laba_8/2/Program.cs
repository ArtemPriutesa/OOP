using System;
using System.Globalization;
using System.Threading;

    public abstract class Vehicle
    {
        protected double fuelQuantity;
        protected double fuelConsumptionPerKm;
        protected double tankCapacity;
        public Vehicle(double fuelQuantity, double fuelConsumptionPerKm, double tankCapacity)
        {
            this.fuelConsumptionPerKm = fuelConsumptionPerKm;
            this.tankCapacity = tankCapacity;

            if (fuelQuantity > tankCapacity)
            {
                this.fuelQuantity = 0;
            }
            else
            {
                this.fuelQuantity = fuelQuantity;
            }
        }

        protected void PerformDrive(double distance, double currentConsumption)
        {
            double neededFuel = distance * currentConsumption;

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
        public abstract void Drive(double distance);
        public abstract void Refuel(double liters);
        public override string ToString()
        {
            return $"{this.GetType().Name}: {this.fuelQuantity:F2}";
        }
    }
    public class Car : Vehicle
    {
        private const double AcConsumptionIncrease = 0.9;

        public Car(double fuelQuantity, double fuelConsumptionPerKm, double tankCapacity)
            : base(fuelQuantity, fuelConsumptionPerKm + AcConsumptionIncrease, tankCapacity)
        {
        }

        public override void Drive(double distance)
        {
            this.PerformDrive(distance, this.fuelConsumptionPerKm);
        }
        public override void Refuel(double liters)
        {
            if (liters <= 0)
            {
                Console.WriteLine("Fuel must be a positive number");
                return;
            }
            if (this.fuelQuantity + liters > this.tankCapacity)
            {
                Console.WriteLine($"Cannot fit {liters} fuel in the tank");
                return;
            }
            this.fuelQuantity += liters;
        }
    }
    public class Truck : Vehicle
    {
        private const double AcConsumptionIncrease = 1.6;
        private const double RefuelEfficiency = 0.95;

        public Truck(double fuelQuantity, double fuelConsumptionPerKm, double tankCapacity)
            : base(fuelQuantity, fuelConsumptionPerKm + AcConsumptionIncrease, tankCapacity)
        {
        }
        public override void Drive(double distance)
        {
            this.PerformDrive(distance, this.fuelConsumptionPerKm);
        }
        public override void Refuel(double liters)
        {
            if (liters <= 0)
            {
                Console.WriteLine("Fuel must be a positive number");
                return;
            }
            double fuelToAdd = liters * RefuelEfficiency;
            if (this.fuelQuantity + fuelToAdd > this.tankCapacity)
            {
                Console.WriteLine($"Cannot fit {liters} fuel in the tank");
                return;
            }
            this.fuelQuantity += fuelToAdd;
        }
    }
    public class Bus : Vehicle
    {
        private const double AcConsumptionIncrease = 1.4;

        public Bus(double fuelQuantity, double fuelConsumptionPerKm, double tankCapacity)
            : base(fuelQuantity, fuelConsumptionPerKm, tankCapacity)
        {
        }

        public override void Drive(double distance)
        {
            double consumptionWithAC = this.fuelConsumptionPerKm + AcConsumptionIncrease;
            this.PerformDrive(distance, consumptionWithAC);
        }

        public void DriveEmpty(double distance)
        {
            this.PerformDrive(distance, this.fuelConsumptionPerKm);
        }

        public override void Refuel(double liters)
        {
            if (liters <= 0)
            {
                Console.WriteLine("Fuel must be a positive number");
                return;
            }
            if (this.fuelQuantity + liters > this.tankCapacity)
            {
                Console.WriteLine($"Cannot fit {liters} fuel in the tank");
                return;
            }
            this.fuelQuantity += liters;
        }
    }

    public class Program
    {
        public static void Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            string[] carInfo = Console.ReadLine()!.Split();
            Vehicle car = new Car(double.Parse(carInfo[1]), double.Parse(carInfo[2]), double.Parse(carInfo[3]));

            string[] truckInfo = Console.ReadLine()!.Split();
            Vehicle truck = new Truck(double.Parse(truckInfo[1]), double.Parse(truckInfo[2]), double.Parse(truckInfo[3]));

            string[] busInfo = Console.ReadLine()!.Split();
            Vehicle bus = new Bus(double.Parse(busInfo[1]), double.Parse(busInfo[2]), double.Parse(busInfo[3]));

            int n = int.Parse(Console.ReadLine()!);

            for (int i = 0; i < n; i++)
            {
                string[] parts = Console.ReadLine()!.Split();
                string command = parts[0];
                string vehicleType = parts[1];
                double value = double.Parse(parts[2]);

                if (command == "Drive")
                {
                    if (vehicleType == "Car") car.Drive(value);
                    else if (vehicleType == "Truck") truck.Drive(value);
                    else if (vehicleType == "Bus") bus.Drive(value);
                }
                else if (command == "DriveEmpty")
                {
                    if (vehicleType == "Bus")
                    {
                        ((Bus)bus).DriveEmpty(value);
                    }
                }
                else if (command == "Refuel")
                {
                    if (vehicleType == "Car") car.Refuel(value);
                    else if (vehicleType == "Truck") truck.Refuel(value);
                    else if (vehicleType == "Bus") bus.Refuel(value);
                }
            }

            
            Console.WriteLine(car);
            Console.WriteLine(truck);
            Console.WriteLine(bus);
        }
    }

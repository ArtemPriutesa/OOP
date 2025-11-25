using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;


public abstract class Food
    {
        public int Quantity { get; set; }
    }

    public class Vegetable : Food { }
    public class Meat : Food { }
    public class Seeds : Food { }
    public class Fruit : Food { }

    public abstract class Animal
    {
        public string Name { get; set; }
        public double Weight { get; set; }
        public int FoodEaten { get; set; }

        public Animal(string name, double weight)
        {
            Name = name;
            Weight = weight;
            FoodEaten = 0;
        }

        protected abstract double WeightGainFactor { get; }
        protected abstract IReadOnlyCollection<Type> PreferredFoodTypes { get; }

        public abstract void MakeSound();

        public virtual void Eat(Food food)
        {
            Type foodType = food.GetType();

            if (!PreferredFoodTypes.Contains(foodType))
            {
                Console.WriteLine($"{this.GetType().Name} does not eat {foodType.Name}!");
            }
            else
            {
                this.FoodEaten += food.Quantity;
                this.Weight += food.Quantity * this.WeightGainFactor;
            }
        }
    }

    public abstract class Bird : Animal
    {
        public double WingSize { get; set; }

        public Bird(string name, double weight, double wingSize) : base(name, weight)
        {
            WingSize = wingSize;
        }
        public override string ToString()
        {
            return $"{this.GetType().Name} [{Name}, {WingSize}, {Weight}, {FoodEaten}]";
        }
    }

    public abstract class Mammal : Animal
    {
        public string LivingRegion { get; set; }

        public Mammal(string name, double weight, string livingRegion) : base(name, weight)
        {
            LivingRegion = livingRegion;
        }
        public override string ToString()
        {
            return $"{this.GetType().Name} [{Name}, {Weight}, {LivingRegion}, {FoodEaten}]";
        }
    }

    public abstract class Feline : Mammal
    {
        public string Breed { get; set; }

        public Feline(string name, double weight, string livingRegion, string breed)
            : base(name, weight, livingRegion)
        {
            Breed = breed;
        }
        public override string ToString()
        {
            return $"{this.GetType().Name} [{Name}, {Breed}, {Weight}, {LivingRegion}, {FoodEaten}]";
        }
    }
    public class Owl : Bird
    {
        protected override double WeightGainFactor => 0.25;
        protected override IReadOnlyCollection<Type> PreferredFoodTypes => new List<Type> { typeof(Meat) };

        public Owl(string name, double weight, double wingSize) : base(name, weight, wingSize) { }
        public override void MakeSound() => Console.WriteLine("Hoot Hoot");
    }

    public class Hen : Bird
    {
        protected override double WeightGainFactor => 0.35;
        protected override IReadOnlyCollection<Type> PreferredFoodTypes => new List<Type>();

        public Hen(string name, double weight, double wingSize) : base(name, weight, wingSize) { }
        public override void MakeSound() => Console.WriteLine("Cluck");
        public override void Eat(Food food)
        {
            this.FoodEaten += food.Quantity;
            this.Weight += food.Quantity * this.WeightGainFactor;
        }
    }

    public class Mouse : Mammal
    {
        protected override double WeightGainFactor => 0.10;
        protected override IReadOnlyCollection<Type> PreferredFoodTypes => new List<Type> { typeof(Vegetable), typeof(Fruit) };
        public Mouse(string name, double weight, string livingRegion) : base(name, weight, livingRegion) { }
        public override void MakeSound() => Console.WriteLine("Squeak");
    }

    public class Dog : Mammal
    {
        protected override double WeightGainFactor => 0.40;
        protected override IReadOnlyCollection<Type> PreferredFoodTypes => new List<Type> { typeof(Meat) };
        public Dog(string name, double weight, string livingRegion) : base(name, weight, livingRegion) { }
        public override void MakeSound() => Console.WriteLine("Woof!");
    }

    public class Cat : Feline
    {
        protected override double WeightGainFactor => 0.30;
        protected override IReadOnlyCollection<Type> PreferredFoodTypes => new List<Type> { typeof(Vegetable), typeof(Meat) };
        public Cat(string name, double weight, string livingRegion, string breed)
            : base(name, weight, livingRegion, breed) { }
        public override void MakeSound() => Console.WriteLine("Meow");
    }

    public class Tiger : Feline
    {
        protected override double WeightGainFactor => 1.00;
        protected override IReadOnlyCollection<Type> PreferredFoodTypes => new List<Type> { typeof(Meat) };

        public Tiger(string name, double weight, string livingRegion, string breed)
            : base(name, weight, livingRegion, breed) { }
        public override void MakeSound() => Console.WriteLine("ROAR!!!");
    }


    public class Program
    {
        public static void Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            List<Animal> animals = new List<Animal>();
            string animalLine;

            
            while ((animalLine = Console.ReadLine()!) != "End")
            {
                try
                {
                    Animal animal = CreateAnimal(animalLine);
                    
                    string foodLine = Console.ReadLine()!;
                    Food food = CreateFood(foodLine);
                    
                    animal.MakeSound();
                    
                    animal.Eat(food);
                    
                    animals.Add(animal);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing input: {ex.Message}");
                }
            }

            foreach (var animal in animals)
            {
                Console.WriteLine(animal.ToString());
            }
        }
        private static Animal CreateAnimal(string animalLine)
        {
            string[] parts = animalLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string type = parts[0];
            string name = parts[1];
            double weight = double.Parse(parts[2]);

            switch (type)
            {
                case "Owl":
                    return new Owl(name, weight, double.Parse(parts[3]));
                case "Hen":
                    return new Hen(name, weight, double.Parse(parts[3]));
                case "Mouse":
                    return new Mouse(name, weight, parts[3]);
                case "Dog":
                    return new Dog(name, weight, parts[3]);
                case "Cat":
                    return new Cat(name, weight, parts[3], parts[4]);
                case "Tiger":
                    return new Tiger(name, weight, parts[3], parts[4]);
                default:
                    throw new ArgumentException("Invalid animal type!");
            }
        }

        private static Food CreateFood(string foodLine)
        {
            string[] parts = foodLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string type = parts[0];
            int quantity = int.Parse(parts[1]);

            switch (type)
            {
                case "Vegetable":
                    return new Vegetable { Quantity = quantity };
                case "Meat":
                    return new Meat { Quantity = quantity };
                case "Seeds":
                    return new Seeds { Quantity = quantity };
                case "Fruit":
                    return new Fruit { Quantity = quantity };
                default:
                    throw new ArgumentException("Invalid food type!");
            }
        }
    }

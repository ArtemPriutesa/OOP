using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

public static class Modifiers
{
    //словники для калорійності
    public static readonly Dictionary<string, double> Flour = new Dictionary<string, double>
    {
        { "White", 1.5 }, { "Wholegrain", 1.0 }
    };
    public static readonly Dictionary<string, double> Baking = new Dictionary<string, double>
    {
        { "Crispy", 0.9 }, { "Chewy", 1.1 }, { "Homemade", 1.0 }
    };
    public static readonly Dictionary<string, double> Topping = new Dictionary<string, double>
    {
        { "Meat", 1.2 }, { "Veggies", 0.8 }, { "Cheese", 1.1 }, { "Sauce", 0.9 }
    };
}

public class Dough
{

    private const double BaseCals = 2.0;
    // Властивості
    public string FlourType { get; private set; }
    public string BakingTechnique { get; private set; }
    public double Weight { get; private set; }

    public Dough(string flourType, string bakingTechnique, double weight)
    {
        // перевірки вводу
        ValidateFlourType(flourType);
        ValidateBakingTechnique(bakingTechnique);
        ValidateWeight(weight);

        this.FlourType = flourType;
        this.BakingTechnique = bakingTechnique;
        this.Weight = weight;
    }
    public double Calories
    {
        get
        {
            if (!Modifiers.Flour.TryGetValue(this.FlourType, out double flourModifier))
            {
                throw new ArgumentException($"Invalid flour type: {this.FlourType}");
            }

            if (!Modifiers.Baking.TryGetValue(this.BakingTechnique, out double bakingModifier))
            {
                throw new ArgumentException($"Invalid baking technique: {this.BakingTechnique}");
            }

            return BaseCals * this.Weight * flourModifier * bakingModifier;
        }
    }   

    // перевірка вводу
    private static void ValidateFlourType(string value)
    {
        if (!Modifiers.Flour.ContainsKey(value))
        {
            throw new ArgumentException("Invalid type of dough.");
        }
    }
    private static void ValidateBakingTechnique(string value)
    {
        if (!Modifiers.Baking.ContainsKey(value))
        {
            throw new ArgumentException("Invalid type of dough.");
        }
    }
    private static void ValidateWeight(double value)
    {
        if (value < 1 || value > 200)
        {
            throw new ArgumentException("Dough weight should be in the range [1..200].");
        }
    }
}

public class Topping
{
    private const double BaseCals = 1.0;

    public string Name { get; private set; }
    public double Weight { get; private set; }

    public Topping(string name, double weight)
    {
        ValidateName(name);
        ValidateWeight(name, weight);

        this.Name = name;
        this.Weight = weight;
    }

    public double Calories
    {
        get
        {
            // розрахунок калорійності
            if (!Modifiers.Topping.TryGetValue(this.Name, out double toppingModifier))
            {
                throw new ArgumentException($"Invalid topping type: {this.Name}");
            }
            return BaseCals * this.Weight * toppingModifier;
        }
    }
    // Приватні методи валідації
    private static void ValidateName(string value)
    {
        if (!Modifiers.Topping.ContainsKey(value))
        {
            throw new ArgumentException($"Cannot place {value} on top of your pizza.");
        }
    }
    private static void ValidateWeight(string name, double value)
    {
        if (value < 1 || value > 50)
        {
            throw new ArgumentException($"{name} weight should be in the range [1..50].");
        }
    }
}
public class Pizza
{
    // Приватні поля
    private readonly List<Topping> toppings;

    // Властивості
    public string Name { get; private set; }
    public Dough Dough { get; private set; }
    // Конструктор 
    public Pizza(string name, Dough dough)
    {
        ValidateName(name);

        this.Name = name;
        this.Dough = dough;
        this.toppings = new List<Topping>();
    }
    // Метод додавання начинки
    public void AddTopping(Topping topping)
    {
        if (this.toppings.Count >= 10)
        {
            throw new ArgumentException("Number of toppings should be in range [0..10].");
        }
        this.toppings.Add(topping);
    }

    // Розрахунок загальних калорій в гетері (спрощення)
    public double TotalCalories
    {
        get
        {
            double totalCalories = this.Dough.Calories;
            totalCalories += this.toppings.Sum(t => t.Calories);
            return totalCalories;
        }
    }
    // приватні методи валідації
    private static void ValidateName(string value)
    {
        if (value.Length < 1 || value.Length > 15)
        {
            throw new ArgumentException("Pizza name should be between 1 and 15 symbols.");
        }
    }
}
public class PizzaCalculat
{
    public static void Main(string[] args)
    {
        try
        {
            //читання параметрів піци
            string pizzaLine = Console.ReadLine();
            if (pizzaLine == "END" || pizzaLine == null) return;
            string pizzaName = pizzaLine.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).First();

            string doughLine = Console.ReadLine();
            if (doughLine == "END" || doughLine == null) return;
            string[] dt = doughLine.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).ToArray();

            Dough dough = new Dough(dt[0], dt[1], double.Parse(dt[2]));

            // створення піци
            Pizza pizza = new Pizza(pizzaName, dough);

            // додавання начинок
            string toppingLine;
            while ((toppingLine = Console.ReadLine()) != "END")
            {
                if (string.IsNullOrWhiteSpace(toppingLine)) continue;
                string[] tt = toppingLine.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).ToArray(); 

                if (tt.Length < 2) continue;

                Topping topping = new Topping(tt[0], double.Parse(tt[1]));
                pizza.AddTopping(topping);
            }

            // виведення параметрів піци
            Console.WriteLine($"{pizza.Name} - {pizza.TotalCalories:F2} Calories.");
            Console.ReadLine();
        }і
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        
    }
}
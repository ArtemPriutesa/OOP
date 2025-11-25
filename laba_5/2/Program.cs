using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
public class Person
{
    private string name;
    private double money;
    private readonly List<Product> bagOfProducts;

    // Конструктор з перевірками
    public Person(string name, double money)
    {
        
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }
        this.name = name;

        
        if (money < 0)
        {
            throw new ArgumentException("Money cannot be negative");
        }
        this.money = money;

        this.bagOfProducts = new List<Product>();
    }
    // Властивості тільки для читання
    public string Name => this.name;
    public double Money => this.money;
    public IReadOnlyList<Product> BagOfProducts => this.bagOfProducts;
    // Метод спроби купити продукт
    public bool TryBuyProduct(Product product)
    {
        if (this.money >= product.Cost)
        {
            this.money -= product.Cost;
            this.bagOfProducts.Add(product);
            return true;
        }
        return false;
    }
    // перевизначення методу для виводу інформації про людину
    public override string ToString()
    {
        if (this.bagOfProducts.Count == 0)
        {
            return $"{this.Name} - Nothing bought";
        }

        string boughtItems = string.Join(", ", this.bagOfProducts.Select(p => p.Name));
        return $"{this.Name} - {boughtItems}";
    }
}
//клас продукт
public class Product
{
    private string name;
    private double cost;
    //конструктор з перевірками
    public Product(string name, double cost)
    {
        
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }
        this.name = name;

        
        if (cost < 0)
        {
            throw new ArgumentException("Money cannot be negative");
        }
        this.cost = cost;
    }
    //властивості тільки для читання
    public string Name => this.name;
    public double Cost => this.cost;
}


// Головна програма
public class ShoppingProgram
{
    public static void Main(string[] args)
    {
        Dictionary<string, Person> people = new Dictionary<string, Person>();
        Dictionary<string, Product> products = new Dictionary<string, Product>();

        try
        {
            //зчитування людей і продуктів
            ReadPeople(people);
            ReadProducts(products);
            ProcessPurchases(people, products);
            PrintResults(people);
        }
        //обробка виключень
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    //читання людей
    private static void ReadPeople(Dictionary<string, Person> people)
    {
        string input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) return;

        string[] personTokens = input.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var token in personTokens)
        {
            string[] parts = token.Split('=');
            string name = parts[0];
            double money = double.Parse(parts[1]);

            Person person = new Person(name, money);
            people.Add(name, person);
        }
    }
    //читання продуктів
    private static void ReadProducts(Dictionary<string, Product> products)
    {
        string input = Console.ReadLine(); 
        if (string.IsNullOrWhiteSpace(input)) return;

        string[] productTokens = input.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var token in productTokens)
        {
            string[] parts = token.Split('=');
            string name = parts[0];
            double cost = double.Parse(parts[1]);

            Product product = new Product(name, cost);
            products.Add(name, product);
        }
    }

    private static void ProcessPurchases(Dictionary<string, Person> people, Dictionary<string, Product> products)
    {
        //обробка команд покупки
        string command;
        while ((command = Console.ReadLine()) != "END")
        {
            if (string.IsNullOrWhiteSpace(command)) continue;

            string[] tokens = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length != 2) continue;

            string personName = tokens[0];
            string productName = tokens[1];

            if (people.ContainsKey(personName) && products.ContainsKey(productName))
            {
                Person person = people[personName];
                Product product = products[productName];

                if (person.TryBuyProduct(product))
                {
                    Console.WriteLine($"{personName} bought {productName}");
                }
                else
                {
                    
                    Console.WriteLine($"{personName} can't afford {productName}");
                }
            }
        }
    }

    private static void PrintResults(Dictionary<string, Person> people)
    {
        Console.WriteLine();

        foreach (var person in people.Values)
        {
            Console.WriteLine(person.ToString());
        }
        Console.ReadLine();
    }
}
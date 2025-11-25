using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

interface IBirthable
{
    string Birthdate { get; }
}
interface IBuyer
{
    int Food { get; }
    void BuyFood();
}

class Citizen : IBirthable, IBuyer
{
    public string Name { get; }
    public int Age { get; }
    public string Id { get; }
    public string Birthdate { get; }
    public int Food { get; private set; }

    public Citizen(string name, int age, string id, string birthdate)
    {
        Name = name;
        Age = age;
        Id = id;
        Birthdate = birthdate;
        Food = 0;
    }

    public void BuyFood()
    {
        Food += 10;
    }
}

class Pet : IBirthable
{
    public string Name { get; }
    public string Birthdate { get; }

    public Pet(string name, string birthdate)
    {
        Name = name;
        Birthdate = birthdate;
    }
}

class Robot
{
    public string Model { get; }
    public string Id { get; }

    public Robot(string model, string id)
    {
        Model = model;
        Id = id;
    }
}

class Rebel : IBuyer
{
    public string Name { get; }
    public int Age { get; }
    public string Group { get; }
    public int Food { get; private set; }

    public Rebel(string name, int age, string group)
    {
        Name = name;
        Age = age;
        Group = group;
        Food = 0;
    }

    public void BuyFood()
    {
        Food += 5;
    }
}

class Program
{
    static void Main(string[] args)
    {
        string? first = Console.ReadLine();
        if (first == null) return;

        if (!int.TryParse(first.Trim(), out int n))
        {
            return;
        }

        var buyersByName = new Dictionary<string, IBuyer>();

        for (int i = 0; i < n; i++)
        {
            var line = Console.ReadLine();
            if (line == null) continue; 
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 4)
            {
                var name = parts[0];
                if (!int.TryParse(parts[1], out int age)) age = 0; 
                var id = parts[2];
                var birth = parts[3];
                var c = new Citizen(name, age, id, birth);
                buyersByName[name] = c;
            }
            else if (parts.Length == 3) 
            {
                var name = parts[0];
                if (!int.TryParse(parts[1], out int age)) age = 0;
                var group = parts[2];
                var r = new Rebel(name, age, group);
                buyersByName[name] = r;
            }
        }

        while (true)
        {
            var cmd = Console.ReadLine();
            if (cmd == null) break;
            if (cmd.Trim() == "End") break;
            var name = cmd.Trim();
            if (buyersByName.TryGetValue(name, out IBuyer buyer))
            {
                buyer.BuyFood();
            }
        }

        int totalFood = buyersByName.Values.Sum(b => b.Food);
        Console.WriteLine(totalFood);
        Console.ReadLine();
    }
}
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

interface IBirthable
{
    string Birthdate { get; }
}

class Citizen : IBirthable
{
    public string Name { get; }
    public int Age { get; }
    public string Id { get; }
    public string Birthdate { get; }

    public Citizen(string name, int age, string id, string birthdate)
    {
        Name = name;
        Age = age;
        Id = id;
        Birthdate = birthdate;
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

class Program
{
    static void Main(string[] args)
    {
        var birthables = new List<IBirthable>();

        string? line;
        while (true)
        {
            line = Console.ReadLine();
            if (line == null)
                return; // EOF

            if (line.Trim() == "End")
                break;

            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;

            var type = parts[0];
            if (type == "Citizen")
            {
                // Expected: Citizen <name> <age> <id> <date>
                if (parts.Length >= 5)
                {
                    var name = parts[1];
                    if (!int.TryParse(parts[2], out int age)) age = 0;
                    var id = parts[3];
                    var date = parts[4];
                    birthables.Add(new Citizen(name, age, id, date));
                }
            }
            else if (type == "Pet")
            {
                // Expected: Pet <name> <date>
                if (parts.Length >= 3)
                {
                    var name = parts[1];
                    var date = parts[2];
                    birthables.Add(new Pet(name, date));
                }
            }
            else if (type == "Robot")
            {
                // Robot - ignore for birthdays
                // Expected: Robot <model> <id>
                // no action needed for birthdates
            }
            // else: unknown type - ignore
        }

        // Після End читаємо рік
        var yearLine = Console.ReadLine();
        if (yearLine == null) return;
        yearLine = yearLine.Trim();
        if (!int.TryParse(yearLine, out int year)) return;

        foreach (var b in birthables)
        {
            // Парсимо формат dd/MM/yyyy
            if (DateTime.TryParseExact(b.Birthdate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            {
                if (dt.Year == year)
                {
                    Console.WriteLine(dt.ToString("dd/MM/yyyy"));
                }
            }
            else
            {
                // Спробуємо інші формати, наприклад d/M/yyyy
                if (DateTime.TryParseExact(b.Birthdate, new[] { "d/M/yyyy", "d/MM/yyyy", "dd/M/yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt2))
                {
                    if (dt2.Year == year)
                        Console.WriteLine(dt2.ToString("dd/MM/yyyy"));
                }
            }
        }
    }
}

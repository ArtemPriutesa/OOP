using System;
using System.Collections.Generic;
using System.Linq;

public class Person
{
    public string Name { get; set; } = string.Empty;
    public int Group { get; set; }
}

public class Program
{
    public static void Main(string[] args)
    {
        List<Person> people = new List<Person>();
        string? input;

        while ((input = Console.ReadLine()) != null && input != "END")
        {
            var parts = input.Split(' ');
            int group = int.Parse(parts.Last());
            string name = string.Join(" ", parts.Take(parts.Length - 1));
            
            people.Add(new Person 
            { 
                Name = name, 
                Group = group 
            });
        }

        var groups = people.GroupBy(p => p.Group)
                           .OrderByDescending(g => g.Key);

        foreach (var group in groups)
        {
            var names = string.Join(", ", group.Select(p => p.Name));
            Console.WriteLine($"{group.Key} - {names}");
        }
    }
}
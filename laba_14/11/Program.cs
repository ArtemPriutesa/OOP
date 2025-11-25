using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var guests = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        
        List<string> filters = new List<string>();

        string command;
        while ((command = Console.ReadLine()) != "Print")
        {
            string[] args = command.Split(';');
            string action = args[0];      
            string filterType = args[1];  
            string filterParam = args[2];
            
            string filterKey = $"{filterType}_{filterParam}";

            if (action == "Add filter")
            {
                filters.Add(filterKey);
            }
            else if (action == "Remove filter")
            {
                filters.Remove(filterKey);
            }
        }

        foreach (var filter in filters)
        {
            string[] parts = filter.Split('_');
            string type = parts[0];
            string param = parts[1];
            
            Predicate<string> predicate = GetPredicate(type, param);
            
            guests.RemoveAll(predicate);
        }

        Console.WriteLine(string.Join(" ", guests));
    }

    static Predicate<string> GetPredicate(string type, string param)
    {
        switch (type)
        {
            case "Starts with": return p => p.StartsWith(param);
            case "Ends with": return p => p.EndsWith(param);
            case "Length": return p => p.Length == int.Parse(param);
            case "Contains": return p => p.Contains(param);
            default: return p => false;
        }
    }
}
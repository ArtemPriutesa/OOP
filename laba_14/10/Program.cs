using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var guests = Console.ReadLine()!
            .Split(new[]{' '}, StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        string command;
        
        while ((command = Console.ReadLine()!) != "Party!")
        {
            string[] cmdArgs = command.Split();
            
            if (cmdArgs.Length < 3) continue; 
            
            string action = cmdArgs[0];
            string criteria = cmdArgs[1]; 
            string value = cmdArgs[2];

            Predicate<string> predicate = GetPredicate(criteria, value);

            if (action == "Remove")
            {
                guests.RemoveAll(predicate);
            }
            else if (action == "Double")
            {
                var matches = guests.FindAll(predicate);
                
                if (matches.Any())
                {
                    List<string> newGuestList = new List<string>();
                    foreach (var guest in guests)
                    {
                        newGuestList.Add(guest);
                        if (predicate(guest))
                        {
                            newGuestList.Add(guest);
                        }
                    }
                    guests = newGuestList;
                }
            }
        }
        if (guests.Any())
            Console.WriteLine($"{string.Join(", ", guests)} are going to the party!");
        else
            Console.WriteLine("Nobody is going to the party!");
    }
    static Predicate<string> GetPredicate(string criteria, string value)
    {
        switch (criteria)
        {
            case "StartsWith": return n => n.StartsWith(value);
            case "EndsWith": return n => n.EndsWith(value);
            case "Length": return n => n.Length == int.Parse(value);
            default: return n => false;
        }
    }
}
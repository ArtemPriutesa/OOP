using System;
using System.Collections.Generic;
using System.Linq;

class Program
{

    static string GetItemType(string name)
    {
        if (name.Equals("Gold", StringComparison.OrdinalIgnoreCase)) return "Gold";
        if (name.Length == 3) return "Cash";
        if (name.Length >= 4 && name.EndsWith("gem", StringComparison.OrdinalIgnoreCase)) return "Gem";
        return null;
    }

    static void Main()
    {

        double capacity = double.Parse(Console.ReadLine() ?? "0");
        string[] parts = (Console.ReadLine() ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var bag = new Dictionary<string, Dictionary<string, long>>(StringComparer.OrdinalIgnoreCase)
        {
            { "Gold", new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase) },
            { "Gem",  new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase) },
            { "Cash", new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase) }
        };

        long Used()
        {
            return bag["Gold"].Values.Sum() + bag["Gem"].Values.Sum() + bag["Cash"].Values.Sum();
        }

        long SumOf(string type) => bag[type].Values.Sum();

        for (int i = 0; i < parts.Length; i += 2)
        {
            string name = parts[i];
            if (i + 1 >= parts.Length) break;
            if (!long.TryParse(parts[i + 1], out long amount)) continue;
            string type = GetItemType(name);
            if (type == null) continue;


            if (Used() + amount > capacity) continue;

            // імітуємо додовання
            long newGold = SumOf("Gold") + (type == "Gold" ? amount : 0);
            long newGem = SumOf("Gem") + (type == "Gem" ? amount : 0);
            long newCash = SumOf("Cash") + (type == "Cash" ? amount : 0);

            if (!(newGold >= newGem && newGem >= newCash)) continue;


            if (!bag[type].ContainsKey(name)) bag[type][name] = 0;
            bag[type][name] += amount;
        }


        var typesOrder = new[] { "Gold", "Gem", "Cash" };

        foreach (var type in typesOrder)
        {
            long total = SumOf(type);
            if (total <= 0) continue;

            Console.WriteLine($"<{type}> ${total}");

            //сортування
            foreach (var kv in bag[type].OrderByDescending(k => k.Key).ThenBy(k => k.Value))
            {
                Console.WriteLine($"##{kv.Key} - {kv.Value}");
            }
        }
        Console.ReadLine();
    }
 
}
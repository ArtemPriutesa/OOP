using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            var line = Console.ReadLine() ?? string.Empty;
            if (line.Length > 1000)
            {
                Console.WriteLine("Error: input length exceeds 1000 characters.");
                return;
            }

            var items = line
                .Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToArray();
            if (items.Length < 1 || items.Length > 100)
            {
                Console.WriteLine("Error: number of food items must be between 1 and 100.");
                return;
            }

            int totalHappiness = items.Select(FoodFactory.GetHappiness).Sum();

            Console.WriteLine(totalHappiness);
            Console.WriteLine(MoodFactory.GetMood(totalHappiness));
            Console.ReadLine();
        }
        catch (Exception ex) { 
            Console.WriteLine("Error: " + ex.Message);
            Console.ReadLine();
        }
    }
}   

static class FoodFactory
{
    private static readonly Dictionary<string, int> HappinessByFood =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "cram", 2 },
            { "lembas", 3 },
            { "apple", 1 },
            { "melon", 1 },
            { "honeycake", 5 },
            { "mushrooms", -10 }
        };

    public static int GetHappiness(string? food)
    {
        if (string.IsNullOrWhiteSpace(food)) return 0;
        var key = food.Trim();
        return HappinessByFood.TryGetValue(key, out var points) ? points : -1;
    }
}

static class MoodFactory
{
    public static string GetMood(int totalHappiness)
    {
        if (totalHappiness < -5) return "Angry";
        if (totalHappiness <= 0) return "Sad";
        if (totalHappiness <= 15) return "Happy";
        return "Special";
    }
}
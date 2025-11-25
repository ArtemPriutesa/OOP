using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> gems = Console.ReadLine()!
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();

        Dictionary<string, Func<List<int>, int, bool>> activeFilters = new Dictionary<string, Func<List<int>, int, bool>>();

        string command;
        while ((command = Console.ReadLine()!) != "Forge") 
        {
            string[] parts = command.Split(';'); 
            if (parts.Length < 3) continue; 
            
            string action = parts[0];       
            string filterType = parts[1];   
            
            int parameter = int.Parse(parts[2]);

            string dictKey = $"{filterType}_{parameter}";

            if (action == "Exclude")
            {
                activeFilters[dictKey] = GetFilterLogic(filterType, parameter);
            }
            else if (action == "Reverse")
            {
                if (activeFilters.ContainsKey(dictKey))
                {
                    activeFilters.Remove(dictKey);
                }
            }
        }

        List<int> result = new List<int>();

        for (int i = 0; i < gems.Count; i++)
        {
            bool isExcluded = false;
            foreach (var filterFunc in activeFilters.Values)
            {
                if (filterFunc(gems, i))
                {
                    isExcluded = true;
                    break;
                }
            }

            if (!isExcluded)
            {
                result.Add(gems[i]);
            }
        }

        Console.WriteLine(string.Join(" ", result));
        Console.ReadLine();
    }

    static Func<List<int>, int, bool> GetFilterLogic(string type, int targetSum)
    {
        switch (type)
        {
            case "Sum Left":
                return (list, index) =>
                {
                    int leftValue = (index > 0) ? list[index - 1] : 0;
                    return (list[index] + leftValue) == targetSum;
                };

            case "Sum Right":
                return (list, index) =>
                {
                    int rightValue = (index < list.Count - 1) ? list[index + 1] : 0;
                    return (list[index] + rightValue) == targetSum;
                };

            case "Sum Left Right":
                return (list, index) =>
                {
                    int leftValue = (index > 0) ? list[index - 1] : 0;
                    int rightValue = (index < list.Count - 1) ? list[index + 1] : 0;
                    return (leftValue + list[index] + rightValue) == targetSum;
                };

            default:
                return (l, i) => false;
        }
    }
}
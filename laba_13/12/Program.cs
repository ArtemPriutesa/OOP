using System;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    public static void Main(string[] args)
    {
        var companiesData = new Dictionary<string, Dictionary<string, int>>();
        
        var productOrder = new Dictionary<string, List<string>>();

        int n = int.Parse(Console.ReadLine() ?? "0");

        for (int i = 0; i < n; i++)
        {
            string input = Console.ReadLine() ?? "| | 0 |";
    
            var parts = input.Trim('|', ' ').Split(new[] { " - " }, StringSplitOptions.None);//приберає лишні символи
            
            string company = parts[0].Trim();
            int amount = int.Parse(parts[1].Trim().Split(' ')[0]);
            string product = parts[1].Trim().Split(' ')[1];
            //якщо нема таких продуктів та компаній то створює нові словники
            if (!companiesData.ContainsKey(company))
            {
                companiesData[company] = new Dictionary<string, int>();
                productOrder[company] = new List<string>();
            }
            //якщо ми бачимо цей продукт в цієї компанії вперше.
            if (!companiesData[company].ContainsKey(product))
            {
                companiesData[company][product] = 0;
                productOrder[company].Add(product); 
            }
            
            companiesData[company][product] += amount;
        }

        foreach (var companyEntry in companiesData.OrderBy(kvp => kvp.Key))
        {
            string companyName = companyEntry.Key;
            var products = companyEntry.Value;
            var orderList = productOrder[companyName];

            var productSummaries = new List<string>();
            
            foreach (string productName in orderList)
            {
                productSummaries.Add($"{productName}-{products[productName]}");
            }

            Console.WriteLine($"{companyName}: {string.Join(", ", productSummaries)}");
        }
    }
}
using System;
using System.Globalization;

public class PriceCalculator
{
    public enum Season
    {
        Spring,
        Autumn,
        Winter,
        Summer
    }

    public enum DiscountType
    {
        VIP,
        SecondVisit,
        None
    }

    private static double GetSeasonMultiplier(Season season)
    {
        switch (season)
        {
            case Season.Spring: return 1.0;
            case Season.Autumn: return 2.0;
            case Season.Winter: return 3.0;
            case Season.Summer: return 4.0;
            default: return 1.0; 
        }
    }

    private static double GetDiscountRate(DiscountType type)
    {
        switch (type)
        {
            case DiscountType.VIP: return 0.20;
            case DiscountType.SecondVisit: return 0.10;
            case DiscountType.None:
            default: return 0.00;
        }
    }
    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string inputLine = Console.ReadLine();
        if (string.IsNullOrEmpty(inputLine)) return;

        string[] inputTokens = inputLine.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        if (inputTokens.Length < 3) return;

        if (!double.TryParse(inputTokens[0], out double pricePerDay)) return;

        if (!int.TryParse(inputTokens[1], out int numberOfDays)) return;

        if (!Enum.TryParse(inputTokens[2], true, out Season season)) return;

        DiscountType discountType = DiscountType.None;
        if (inputTokens.Length > 3)
        {
            Enum.TryParse(inputTokens[3], true, out discountType);
        }

       
        double seasonMultiplier = GetSeasonMultiplier(season);
        double discountRate = GetDiscountRate(discountType);

       
        double totalBaseCost = pricePerDay * numberOfDays;
        double costAfterSeason = totalBaseCost * seasonMultiplier;
        double finalCost = costAfterSeason * (1.0 - discountRate);
        Console.WriteLine($"{finalCost:F2}");

        Console.ReadLine(); 
    }
}
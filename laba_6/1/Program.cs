using System;
using System.Text;
using System.Globalization;

public class Book
{
    private string author;
    private string title;
    private decimal price;

    public Book(string author, string title, decimal price)
    {
        this.Author = author;
        this.Title = title;
        this.Price = price;
    }

    public string Author
    {
        get => this.author;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Author not valid!");

            var trimmed = value.Trim();
            var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 1 && char.IsDigit(parts[1][0]))
                throw new ArgumentException("Author not valid!");

            this.author = trimmed;
        }
    }

    public string Title
    {
        get => this.title;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                throw new ArgumentException("Title not valid!");

            this.title = value.Trim();
        }
    }

    public virtual decimal Price
    {
        get => this.price;
        set
        {
            if (value <= 0m)
                throw new ArgumentException("Price not valid!");
            this.price = value;
        }
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Type: {this.GetType().Name}");
        sb.AppendLine($"Title: {this.Title}");
        sb.AppendLine($"Author: {this.Author}");
        sb.AppendLine($"Price: {this.Price:F2}");
        return sb.ToString().TrimEnd();
    }
}

public class GoldenEditionBook : Book
{
    public GoldenEditionBook(string author, string title, decimal price)
        : base(author, title, price)
    {
    }

    public override decimal Price
    {
        get => base.Price * 1.3m;
        set => base.Price = value;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string author = Console.ReadLine() ?? string.Empty;
            string title = Console.ReadLine() ?? string.Empty;
            if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
                throw new ArgumentException("Price not valid!");

            Book book = new Book(author, title, price);
            GoldenEditionBook golden = new GoldenEditionBook(author, title, price);

            Console.WriteLine(book);
            Console.WriteLine();
            Console.WriteLine(golden);
            Console.ReadLine();
        }
        catch (ArgumentException ae)
        {
            Console.WriteLine(ae.Message);
            Console.ReadLine();
        }
    }
}
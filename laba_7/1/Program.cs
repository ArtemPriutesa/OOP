using System;
using System.Linq;
interface IValidator<T>
{
    bool IsValid(T item);
}

interface IStorageItem
{
    string Display();
}
class PhoneNumber : IStorageItem
{
    private string Number { get; }

    public PhoneNumber(string number) => Number = number;

    public string Display() => $"Calling... {Number}";

    public override string ToString() => Number;
}
class Website : IStorageItem
{
    private string Url { get; }

    public Website(string url) => Url = url;

    public string Display() => $"Browsing: http://{Url}";

    public override string ToString() => Url;
}
class PhoneValidator : IValidator<string>
{
    public bool IsValid(string phone) =>
        !string.IsNullOrEmpty(phone) && phone.All(char.IsDigit);
}
class UrlValidator : IValidator<string>
{
    public bool IsValid(string url) =>
        !string.IsNullOrEmpty(url) && !url.Any(char.IsDigit);
}
class Program
{
    static readonly PhoneValidator phoneValidator = new PhoneValidator();
    static readonly UrlValidator urlValidator = new UrlValidator();

    static void Main(string[] args)
    {
         
        string phonesLine = Console.ReadLine() ?? string.Empty;
        string urlsLine = Console.ReadLine() ?? string.Empty;

        var phoneTokens = phonesLine
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var urlTokens = urlsLine
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (var token in phoneTokens)
        {
            if (phoneValidator.IsValid(token))
            {
                var phone = new PhoneNumber(token);
                Console.WriteLine(phone.Display());
            }
            else
            {
                Console.WriteLine("Invalid number!");
            }
        }

        foreach (var token in urlTokens)
        {
            if (urlValidator.IsValid(token))
            {
                var site = new Website(token);
                Console.WriteLine(site.Display());
            }
            else
            {
                Console.WriteLine("Invalid URL!");
            }
        }
        Console.ReadLine();
    }
}

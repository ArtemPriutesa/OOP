using BookShop.Data;
using BookShop.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BookShop
{
    public class StartUp
    {
        public static void Main()
        {
            using var db = new BookShopContext();
            
            DbInitializer.Seed(db);
            
            Console.WriteLine("База даних готова. Натисніть Enter, щоб почати...");
            Console.ReadLine();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== laba_20 ===");
                Console.WriteLine("2.  Age Restriction");
                Console.WriteLine("3.  Golden Books");
                Console.WriteLine("4.  Books by Price");
                Console.WriteLine("5.  Not Released In");
                Console.WriteLine("6.  Book Titles by Category");
                Console.WriteLine("7.  Released Before Date");
                Console.WriteLine("8.  Author Search");
                Console.WriteLine("9.  Book Search");
                Console.WriteLine("10. Book Search by Author");
                Console.WriteLine("11. Count Books");
                Console.WriteLine("12. Total Book Copies");
                Console.WriteLine("13. Profit by Category");
                Console.WriteLine("14. Most Recent Books");
                Console.WriteLine("15. Increase Prices");
                Console.WriteLine("16. Remove Books");
                Console.WriteLine("0.  Exit");
                Console.Write("\nВведіть номер завдання: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "2": 
                            Console.Write("Введіть вікове обмеження (Minor, Teen, Adult): ");
                            string ageInput = Console.ReadLine();
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetBooksByAgeRestriction(db, ageInput));
                            break;

                        case "3": 
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetGoldenBooks(db));
                            break;

                        case "4": 
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetBooksByPrice(db));
                            break;

                        case "5": 
                            Console.Write("Введіть рік: ");
                            int year = int.Parse(Console.ReadLine());
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetBooksNotReleasedIn(db, year));
                            break;

                        case "6": 
                            Console.Write("Введіть категорії (через пробіл): ");
                            string catsInput = Console.ReadLine();
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetBooksByCategory(db, catsInput));
                            break;

                        case "7": 
                            Console.Write("Введіть дату (dd-MM-yyyy): ");
                            string dateInput = Console.ReadLine();
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetBooksReleasedBefore(db, dateInput));
                            break;

                        case "8": 
                            Console.Write("Введіть закінчення імені автора: ");
                            string authorEnd = Console.ReadLine();
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetAuthorNamesEndingIn(db, authorEnd));
                            break;

                        case "9": 
                            Console.Write("Введіть частину назви книги: ");
                            string bookSearch = Console.ReadLine();
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetBookTitlesContaining(db, bookSearch));
                            break;

                        case "10": 
                            Console.Write("Введіть початок прізвища автора: ");
                            string authorStart = Console.ReadLine();
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetBooksByAuthor(db, authorStart));
                            break;

                        case "11": 
                            Console.Write("Введіть мінімальну довжину назви: ");
                            int length = int.Parse(Console.ReadLine());
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine($"There are {CountBooks(db, length)} books with longer title than {length} symbols");
                            break;

                        case "12": 
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(CountCopiesByAuthor(db));
                            break;

                        case "13": 
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetTotalProfitByCategory(db));
                            break;

                        case "14": 
                            Console.WriteLine("\n--- Result ---");
                            Console.WriteLine(GetMostRecentBooks(db));
                            break;

                        case "15": 
                            Console.WriteLine("Збільшення цін...");
                            IncreasePrices(db);
                            Console.WriteLine("Ціни успішно оновлено!");
                            break;

                        case "16": 
                            Console.WriteLine("Видалення книг...");
                            int deletedCount = RemoveBooks(db);
                            Console.WriteLine($"{deletedCount} books were deleted");
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Сталася помилка: {ex.Message}");
                }

                Console.WriteLine("\nНатисніть Enter, щоб продовжити...");
                Console.ReadLine();
            }
        }
        

        public static string GetBooksByAgeRestriction(BookShopContext context, string command)
        {
            if (!Enum.TryParse(command, true, out AgeRestriction ageRestriction))
            {
                return string.Empty;
            }

            var books = context.Books
                .Where(b => b.AgeRestriction == ageRestriction)
                .OrderBy(b => b.Title)
                .Select(b => b.Title)
                .ToList();

            return string.Join(Environment.NewLine, books);
        }

        public static string GetGoldenBooks(BookShopContext context)
        {
            var books = context.Books
                .Where(b => b.EditionType == EditionType.Gold && b.Copies < 5000)
                .OrderBy(b => b.BookId)
                .Select(b => b.Title)
                .ToList();

            return string.Join(Environment.NewLine, books);
        }

        public static string GetBooksByPrice(BookShopContext context)
        {
            var books = context.Books
                .Where(b => b.Price > 40)
                .OrderByDescending(b => b.Price)
                .Select(b => new { b.Title, b.Price })
                .ToList();

            var sb = new StringBuilder();
            foreach (var book in books)
            {
                sb.AppendLine($"{book.Title} - ${book.Price:F2}");
            }
            return sb.ToString().TrimEnd();
        }

        public static string GetBooksNotReleasedIn(BookShopContext context, int year)
        {
            var books = context.Books
                .Where(b => b.ReleaseDate.HasValue && b.ReleaseDate.Value.Year != year)
                .OrderBy(b => b.BookId)
                .Select(b => b.Title)
                .ToList();

            return string.Join(Environment.NewLine, books);
        }

        public static string GetBooksByCategory(BookShopContext context, string input)
        {
            var categories = input.ToLower().Split(" ", StringSplitOptions.RemoveEmptyEntries);

            var books = context.Books
                .Where(b => b.BookCategories.Any(bc => categories.Contains(bc.Category.Name.ToLower())))
                .OrderBy(b => b.Title)
                .Select(b => b.Title)
                .ToList();

            return string.Join(Environment.NewLine, books);
        }

        
        public static string GetBooksReleasedBefore(BookShopContext context, string date)
        {
            var parsedDate = DateTime.ParseExact(date, "dd-MM-yyyy", CultureInfo.InvariantCulture);

            var books = context.Books
                .Where(b => b.ReleaseDate < parsedDate)
                .OrderByDescending(b => b.ReleaseDate)
                .Select(b => new { b.Title, b.EditionType, b.Price })
                .ToList();

            var sb = new StringBuilder();
            foreach (var book in books)
            {
                sb.AppendLine($"{book.Title} - {book.EditionType} - ${book.Price:F2}");
            }
            return sb.ToString().TrimEnd();
        }

        
        public static string GetAuthorNamesEndingIn(BookShopContext context, string input)
        {
            var authors = context.Authors
                .Where(a => a.FirstName.EndsWith(input))
                .Select(a => new { FullName = a.FirstName + " " + a.LastName })
                .OrderBy(a => a.FullName)
                .ToList();

            return string.Join(Environment.NewLine, authors.Select(a => a.FullName));
        }

        public static string GetBookTitlesContaining(BookShopContext context, string input)
        {
            var books = context.Books
                .Where(b => b.Title.ToLower().Contains(input.ToLower()))
                .OrderBy(b => b.Title)
                .Select(b => b.Title)
                .ToList();

            return string.Join(Environment.NewLine, books);
        }

        public static string GetBooksByAuthor(BookShopContext context, string input)
        {
            var books = context.Books
                .Include(b => b.Author)
                .Where(b => b.Author.LastName.ToLower().StartsWith(input.ToLower()))
                .OrderBy(b => b.BookId)
                .Select(b => new { b.Title, AuthorName = b.Author.FirstName + " " + b.Author.LastName })
                .ToList();

            var sb = new StringBuilder();
            foreach (var book in books)
            {
                sb.AppendLine($"{book.Title} ({book.AuthorName})");
            }
            return sb.ToString().TrimEnd();
        }

        public static int CountBooks(BookShopContext context, int lengthCheck)
        {
            return context.Books.Count(b => b.Title.Length > lengthCheck);
        }

        public static string CountCopiesByAuthor(BookShopContext context)
        {
            
            var authorCopies = context.Authors
                .Select(a => new
                {
                    FullName = a.FirstName + " " + a.LastName,
                    TotalCopies = a.Books.Sum(b => b.Copies)
                })
                .OrderByDescending(x => x.TotalCopies)
                .ToList();

            var sb = new StringBuilder();
            foreach (var item in authorCopies)
            {
                sb.AppendLine($"{item.FullName} - {item.TotalCopies}");
            }
            return sb.ToString().TrimEnd();
        }

        public static string GetTotalProfitByCategory(BookShopContext context)
        {
            var categoryProfits = context.Categories
                .Select(c => new
                {
                    c.Name,
                    Profit = c.CategoryBooks.Sum(cb => cb.Book.Copies * cb.Book.Price)
                })
                .OrderByDescending(x => x.Profit)
                .ThenBy(x => x.Name)
                .ToList();

            var sb = new StringBuilder();
            foreach (var item in categoryProfits)
            {
                sb.AppendLine($"{item.Name} ${item.Profit:F2}");
            }
            return sb.ToString().TrimEnd();
        }

        
        public static string GetMostRecentBooks(BookShopContext context)
        {
            var categories = context.Categories
                .OrderByDescending(c => c.CategoryBooks.Count)
                .Select(c => new
                {
                    CategoryName = c.Name,
                    Books = c.CategoryBooks
                        .OrderByDescending(cb => cb.Book.ReleaseDate) 
                        .Take(3)
                        .Select(cb => new { cb.Book.Title, Year = cb.Book.ReleaseDate.Value.Year })
                        .ToList()
                })
                .ToList();

            var sb = new StringBuilder();
            foreach (var category in categories)
            {
                sb.AppendLine($"--{category.CategoryName}");
                foreach (var book in category.Books)
                {
                    sb.AppendLine($"{book.Title} ({book.Year})");
                }
            }
            return sb.ToString().TrimEnd();
        }

        public static void IncreasePrices(BookShopContext context)
        {
            var books = context.Books
                .Where(b => b.ReleaseDate.HasValue && b.ReleaseDate.Value.Year < 2010)
                .ToList();

            foreach (var book in books)
            {
                book.Price += 5;
            }

            context.SaveChanges();
        }

        public static int RemoveBooks(BookShopContext context)
        {
            var booksToDelete = context.Books
                .Where(b => b.Copies < 4200)
                .ToList();

            int count = booksToDelete.Count;
            context.Books.RemoveRange(booksToDelete);
            context.SaveChanges();

            return count;
        }
    }
}
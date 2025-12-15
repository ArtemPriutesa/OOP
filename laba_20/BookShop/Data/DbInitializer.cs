using Bogus;
using BookShop.Models;
using BookShop.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookShop.Data
{
    public static class DbInitializer
    {
        public static void Seed(BookShopContext context)
        {
            if (context.Books.Any())
            {
                return;
            }

            Randomizer.Seed = new Random(8675309);

            var authorFaker = new Faker<Author>()
                .RuleFor(a => a.FirstName, f => f.Name.FirstName())
                .RuleFor(a => a.LastName, f => f.Name.LastName());

            var authors = authorFaker.Generate(30);
            
            context.Authors.AddRange(authors);
            context.SaveChanges();

            var categoryFaker = new Faker<Category>()
                .RuleFor(c => c.Name, f => f.Commerce.Department());

            var categories = categoryFaker.Generate(10);
            
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // 3. Генерація Книг (Books)
            var bookFaker = new Faker<Book>()
                .RuleFor(b => b.Title, f => f.Lorem.Sentence(3, 2).TrimEnd('.')) // Назва з 3-5 слів
                .RuleFor(b => b.Description, f => f.Lorem.Paragraph())// Опис книги
                .RuleFor(b => b.ReleaseDate, f => f.Date.Past(50)) // Дата за останні 50 років
                .RuleFor(b => b.Copies, f => f.Random.Int(100, 15000))// Кількість копій від 100 до 15000
                .RuleFor(b => b.Price, f => f.Finance.Amount(5, 200)) // Ціна від 5 до 200
                .RuleFor(b => b.EditionType, f => f.PickRandom<EditionType>()) // Випадковий Enum
                .RuleFor(b => b.AgeRestriction, f => f.PickRandom<AgeRestriction>()) // Випадковий Enum
                .RuleFor(b => b.AuthorId, f => f.PickRandom(authors).AuthorId); // Беремо випадкового автора зі створених

            var books = bookFaker.Generate(200); // Генеруємо 200 книг
            
            context.Books.AddRange(books);
            context.SaveChanges();

            var bookCategories = new List<BookCategory>();
            var faker = new Faker();

            foreach (var book in books)
            {
                var randomCategories = faker.PickRandom(categories, faker.Random.Int(1, 3)).ToList();

                foreach (var category in randomCategories)
                {
                    bookCategories.Add(new BookCategory
                    {
                        BookId = book.BookId,
                        CategoryId = category.CategoryId
                    });
                }
            }

            context.BooksCategories.AddRange(bookCategories);
            context.SaveChanges();
        }
    }
}
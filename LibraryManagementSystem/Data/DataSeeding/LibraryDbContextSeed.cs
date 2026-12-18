using System.Text.Json;
using System.Text.Json.Serialization;
using LibraryManagementSystem.Data.Contexts;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data.DataSeeding
{
    public static class LibraryDbContextSeed
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static void Seed(LibraryDbContext context)
        {
            string seedFolder = Path.Combine(AppContext.BaseDirectory, "Data", "DataSeeding", "Files");

            // 1. Seed Authors
            if (!context.Authors.Any())
            {
                var authors = LoadJson<Author>(Path.Combine(seedFolder, "Authors.json"));
                if (authors?.Count > 0)
                {
                    context.Authors.AddRange(authors);
                    context.SaveChanges();
                }
            }

            // 2. Seed Categories
            if (!context.Categories.Any())
            {
                var categories = LoadJson<Category>(Path.Combine(seedFolder, "Categories.json"));
                if (categories?.Count > 0)
                {
                    context.Categories.AddRange(categories);
                    context.SaveChanges();
                }
            }

            // 3. Seed Books (After Authors & Categories because of Foreign Keys)
            if (!context.Books.Any())
            {
                var books = LoadJson<Book>(Path.Combine(seedFolder, "Books.json"));
                if (books?.Count > 0)
                {
                    context.Books.AddRange(books);
                    context.SaveChanges();
                }
            }

            // 4. Seed Members
            if (!context.Members.Any())
            {
                var members = LoadJson<Member>(Path.Combine(seedFolder, "Members.json"));
                if (members?.Count > 0)
                {
                    context.Members.AddRange(members);
                    context.SaveChanges();
                }
            }
        }

        private static List<T>? LoadJson<T>(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<T>>(json, JsonOptions);
        }
    }
}

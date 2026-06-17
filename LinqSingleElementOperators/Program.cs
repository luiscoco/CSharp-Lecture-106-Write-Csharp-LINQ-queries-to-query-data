List<Book> books = new()
{
    new(1, "C# Basics", "Nina Patel", "Programming", 29.99m),
    new(2, "LINQ in Action", "Omar Ruiz", "Programming", 39.99m),
    new(3, "Clean Habits", "Sara Lee", "Self Help", 18.50m),
    new(4, "The Lost Map", "Ivy Stone", "Adventure", 14.99m),
    new(5, "Database Design", "Nina Patel", "Programming", 34.99m),
    new(6, "Quiet Mornings", "Sara Lee", "Self Help", 16.00m),
    new(7, "Space Signal", "Leo Chen", "Science Fiction", 21.25m),
    new(8, "One Good Test", "Maya King", "Programming", 24.00m)
};

ShowCase("First: returns the first Programming book. A match exists.", () =>
{
    Book book = books.First(book => book.Genre == "Programming");
    PrintBook(book);
});

ShowCase("First: throws when no match exists.", () =>
{
    Book book = books.First(book => book.Genre == "Poetry");
    PrintBook(book);
});

ShowCase("FirstOrDefault: returns null when no match exists.", () =>
{
    Book? book = books.FirstOrDefault(book => book.Genre == "Poetry");
    Console.WriteLine(book is null ? "No Poetry book was found." : book.Title);
});

ShowCase("Single: returns the one book with Id 7.", () =>
{
    Book book = books.Single(book => book.Id == 7);
    PrintBook(book);
});

ShowCase("Single: throws when multiple matches exist.", () =>
{
    Book book = books.Single(book => book.Genre == "Programming");
    PrintBook(book);
});

ShowCase("SingleOrDefault: returns null when no match exists.", () =>
{
    Book? book = books.SingleOrDefault(book => book.Title == "Unknown Title");
    Console.WriteLine(book is null ? "No matching title was found." : book.Title);
});

ShowCase("SingleOrDefault: still throws when multiple matches exist.", () =>
{
    Book book = books.SingleOrDefault(book => book.Author == "Sara Lee")!;
    PrintBook(book);
});

Console.WriteLine();
Console.WriteLine("Use First when you only care about the first matching item.");
Console.WriteLine("Use Single when exactly one matching item should exist and duplicates would be a data problem.");
Console.WriteLine("OrDefault versions are safer for no-match scenarios because they return null instead of throwing.");

static void ShowCase(string title, Action action)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
    try
    {
        action();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
    }
}

static void PrintBook(Book book)
{
    Console.WriteLine($"{book.Id}: {book.Title} by {book.Author} ({book.Genre}) - {book.Price:C}");
}

record Book(int Id, string Title, string Author, string Genre, decimal Price);

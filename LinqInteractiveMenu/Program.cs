List<Product> products = new()
{
    new(1, "Laptop", "Electronics", 1200m, true),
    new(2, "Mouse", "Electronics", 25m, true),
    new(3, "Desk Chair", "Office", 180m, false),
    new(4, "Notebook", "Stationery", 4.50m, true),
    new(5, "Monitor", "Electronics", 260m, true),
    new(6, "Coffee Maker", "Kitchen", 95m, false),
    new(7, "Pen Set", "Stationery", 12m, true),
    new(8, "Backpack", "Travel", 45m, true),
    new(9, "Desk Lamp", "Office", 38m, true),
    new(10, "Water Bottle", "Travel", 18m, false)
};

bool keepRunning = true;

while (keepRunning)
{
    Console.WriteLine();
    Console.WriteLine("=== LINQ Interactive Menu ===");
    Console.WriteLine("1. Show all products");
    Console.WriteLine("2. Show products in stock");
    Console.WriteLine("3. Show products sorted by price");
    Console.WriteLine("4. Show cheap products under 50");
    Console.WriteLine("5. Show distinct categories");
    Console.WriteLine("6. Show average price");
    Console.WriteLine("7. Exit");
    Console.Write("Choose an option: ");

    string? input = Console.ReadLine();

    switch (input)
    {
        case "1":
            // No LINQ is needed here because we display the full list.
            PrintProducts("All products", products);
            break;
        case "2":
            // Where filters to products currently in stock.
            PrintProducts("Products in stock", products.Where(product => product.InStock));
            break;
        case "3":
            // OrderBy sorts products from cheapest to most expensive.
            PrintProducts("Products sorted by price", products.OrderBy(product => product.Price));
            break;
        case "4":
            // Where filters to products with a price under 50.
            PrintProducts("Cheap products under 50", products.Where(product => product.Price < 50m));
            break;
        case "5":
            // Select gets categories, Distinct removes duplicates, and OrderBy sorts them.
            PrintLines("Distinct categories", products.Select(product => product.Category).Distinct().OrderBy(category => category));
            break;
        case "6":
            // Average calculates the mean price.
            Console.WriteLine();
            Console.WriteLine($"Average price: {products.Average(product => product.Price):C}");
            break;
        case "7":
            keepRunning = false;
            Console.WriteLine("Goodbye.");
            break;
        default:
            Console.WriteLine("Please enter a number from 1 to 7.");
            break;
    }
}

static void PrintProducts(string title, IEnumerable<Product> products)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
    Console.WriteLine($"{"Id",-4} {"Name",-16} {"Category",-12} {"Price",10} {"In Stock",10}");
    Console.WriteLine(new string('-', 58));

    foreach (Product product in products)
    {
        Console.WriteLine($"{product.Id,-4} {product.Name,-16} {product.Category,-12} {product.Price,10:C} {product.InStock,10}");
    }
}

static void PrintLines(string title, IEnumerable<string> lines)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
    foreach (string line in lines)
    {
        Console.WriteLine(line);
    }
}

record Product(int Id, string Name, string Category, decimal Price, bool InStock);

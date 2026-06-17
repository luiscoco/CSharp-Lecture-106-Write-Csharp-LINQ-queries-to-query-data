List<Product> products = new()
{
    new(1, "Laptop", "Electronics", 1200m, true),
    new(2, "Keyboard", "Electronics", 75m, true),
    new(3, "Desk Chair", "Office", 180m, false),
    new(4, "Notebook", "Stationery", 4.50m, true),
    new(5, "Monitor", "Electronics", 260m, true),
    new(6, "Coffee Maker", "Kitchen", 95m, false),
    new(7, "Standing Desk", "Office", 450m, true),
    new(8, "Pen Set", "Stationery", 12m, true),
    new(9, "Headphones", "Electronics", 140m, false),
    new(10, "Blender", "Kitchen", 130m, true)
};

// Where filters products to only Electronics.
PrintProducts("All products in the Electronics category", products.Where(product => product.Category == "Electronics"));

// Where filters products to prices over 100.
PrintProducts("All products with Price > 100", products.Where(product => product.Price > 100m));

// Where filters products to only those currently available.
PrintProducts("All products currently in stock", products.Where(product => product.InStock));

// OrderBy sorts from the lowest price to the highest price.
PrintProducts("Products sorted by price ascending", products.OrderBy(product => product.Price));

// OrderBy sorts by category first. ThenBy sorts products with the same category by name.
PrintProducts("Products sorted by category and then by name", products.OrderBy(product => product.Category).ThenBy(product => product.Name));

// OrderByDescending puts the highest prices first, and Take keeps only the first 3.
PrintProducts("The 3 most expensive products", products.OrderByDescending(product => product.Price).Take(3));

Console.WriteLine();
Console.WriteLine("Deferred execution: most LINQ queries are not run when you create the query variable.");
Console.WriteLine("They run later, when you loop over the query or convert it with methods like ToList().");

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

record Product(int Id, string Name, string Category, decimal Price, bool InStock);

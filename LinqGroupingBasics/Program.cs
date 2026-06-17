List<Order> orders = new()
{
    new(1, "Maria", "Spain", 125m),
    new(2, "John", "USA", 80m),
    new(3, "Aiko", "Japan", 240m),
    new(4, "Lucia", "Spain", 95m),
    new(5, "Noah", "USA", 310m),
    new(6, "Hana", "Japan", 60m),
    new(7, "Emma", "Germany", 150m),
    new(8, "Luis", "Spain", 45m),
    new(9, "Mia", "Germany", 200m),
    new(10, "Ethan", "USA", 70m),
    new(11, "Ren", "Japan", 180m),
    new(12, "Lena", "Germany", 55m)
};

// GroupBy collects orders that share the same country into groups.
var ordersByCountry = orders
    .GroupBy(order => order.Country)
    .OrderBy(group => group.Key);

Console.WriteLine("=== Orders grouped by country ===");
foreach (var countryGroup in ordersByCountry)
{
    Console.WriteLine();
    Console.WriteLine($"Country: {countryGroup.Key}");
    Console.WriteLine($"Number of orders: {countryGroup.Count()}");
    Console.WriteLine($"Total sales amount: {countryGroup.Sum(order => order.Total):C}");

    foreach (Order order in countryGroup)
    {
        Console.WriteLine($"  Order {order.Id}: {order.CustomerName,-6} {order.Total:C}");
    }
}

// Groups can also be based on calculated values, not only existing properties.
var ordersBySize = orders.GroupBy(order => order.Total >= 100m ? "Total is 100 or more" : "Total is below 100");

Console.WriteLine();
Console.WriteLine("=== Orders grouped by total size ===");
foreach (var sizeGroup in ordersBySize)
{
    Console.WriteLine($"{sizeGroup.Key}: {sizeGroup.Count()} orders");
}

Console.WriteLine();
Console.WriteLine("Grouping is useful when you need reports by category, country, customer, status, or another shared value.");

record Order(int Id, string CustomerName, string Country, decimal Total);

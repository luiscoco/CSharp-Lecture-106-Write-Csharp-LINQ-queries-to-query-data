List<Sale> sales = new()
{
    new(1, "Alicia", "North", 1200m),
    new(2, "Mateo", "South", 850m),
    new(3, "Priya", "East", 1420m),
    new(4, "Alicia", "North", 660m),
    new(5, "Mateo", "West", 2100m),
    new(6, "Noah", "South", 430m),
    new(7, "Priya", "East", 980m),
    new(8, "Alicia", "West", 1750m),
    new(9, "Noah", "North", 510m),
    new(10, "Mateo", "South", 1290m),
    new(11, "Priya", "East", 2250m),
    new(12, "Noah", "West", 760m)
};

// Count tells us how many sales records exist.
Console.WriteLine($"Total number of sales: {sales.Count()}");

// Sum adds all sale amounts.
Console.WriteLine($"Total sales amount: {sales.Sum(sale => sale.Amount):C}");

// Min finds the smallest sale amount.
Console.WriteLine($"Smallest sale: {sales.Min(sale => sale.Amount):C}");

// Max finds the largest sale amount.
Console.WriteLine($"Largest sale: {sales.Max(sale => sale.Amount):C}");

// Average calculates the mean sale amount.
Console.WriteLine($"Average sale amount: {sales.Average(sale => sale.Amount):C}");

IEnumerable<Sale> eastSales = sales.Where(sale => sale.Region == "East");
Console.WriteLine();
Console.WriteLine("=== Aggregates for East region ===");
Console.WriteLine($"Count: {eastSales.Count()}");
Console.WriteLine($"Sum: {eastSales.Sum(sale => sale.Amount):C}");
Console.WriteLine($"Average: {eastSales.Average(sale => sale.Amount):C}");

IEnumerable<Sale> largeSales = sales.Where(sale => sale.Amount > 1000m);
Console.WriteLine();
Console.WriteLine("=== Aggregates for sales greater than 1000 ===");
Console.WriteLine($"Count: {largeSales.Count()}");
Console.WriteLine($"Minimum: {largeSales.Min(sale => sale.Amount):C}");
Console.WriteLine($"Maximum: {largeSales.Max(sale => sale.Amount):C}");
Console.WriteLine($"Sum: {largeSales.Sum(sale => sale.Amount):C}");

Console.WriteLine();
Console.WriteLine("Aggregate operations are important because real apps often need totals, counts, ranges, and averages for reports and dashboards.");

record Sale(int Id, string SalesPerson, string Region, decimal Amount);

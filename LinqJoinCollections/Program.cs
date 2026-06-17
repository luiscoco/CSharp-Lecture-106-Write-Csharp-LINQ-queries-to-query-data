List<Customer> customers = new()
{
    new(1, "Maria"),
    new(2, "John"),
    new(3, "Aiko"),
    new(4, "Emma"),
    new(5, "Luis")
};

List<Order> orders = new()
{
    new(1, 1, "Laptop", 1200m),
    new(2, 1, "Mouse", 25m),
    new(3, 2, "Desk", 300m),
    new(4, 3, "Camera", 650m),
    new(5, 3, "Tripod", 80m),
    new(6, 4, "Notebook", 5m),
    new(7, 4, "Pen Set", 12m),
    new(8, 5, "Monitor", 260m),
    new(9, 2, "Chair", 180m),
    new(10, 5, "Keyboard", 75m)
};

// A join is needed when related information lives in separate collections.
// CustomerId in Order links an order back to the matching Customer Id.
var joinedRows =
    from customer in customers
    join order in orders on customer.Id equals order.CustomerId
    select new
    {
        CustomerName = customer.Name,
        order.ProductName,
        order.Total
    };

Console.WriteLine("=== One joined row per order ===");
foreach (var row in joinedRows)
{
    Console.WriteLine($"{row.CustomerName,-8} {row.ProductName,-10} {row.Total:C}");
}

// GroupJoin keeps each customer once and places all matching orders in a nested collection.
var customersWithOrders =
    from customer in customers
    join order in orders on customer.Id equals order.CustomerId into customerOrders
    select new
    {
        Customer = customer,
        Orders = customerOrders
    };

Console.WriteLine();
Console.WriteLine("=== Each customer with all their orders ===");
foreach (var group in customersWithOrders)
{
    Console.WriteLine();
    Console.WriteLine(group.Customer.Name);
    foreach (Order order in group.Orders)
    {
        Console.WriteLine($"  {order.ProductName,-10} {order.Total:C}");
    }
}

Console.WriteLine();
Console.WriteLine("A normal join creates one row for each matching pair. A group join creates one result per customer with a list of that customer's orders.");

record Customer(int Id, string Name);
record Order(int Id, int CustomerId, string ProductName, decimal Total);

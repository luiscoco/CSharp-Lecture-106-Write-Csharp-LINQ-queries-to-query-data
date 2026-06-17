List<Employee> employees = new()
{
    new(1, "Ava", "IT", 72000m),
    new(2, "Ben", "HR", 48000m),
    new(3, "Carla", "Finance", 65000m),
    new(4, "Diego", "IT", 54000m),
    new(5, "Elena", "HR", 53000m),
    new(6, "Finn", "Sales", 45000m),
    new(7, "Grace", "IT", 81000m),
    new(8, "Hugo", "Finance", 50000m)
};

// Query syntax can feel natural when a query reads like a sentence.
PrintEmployees("Query syntax: Employees from IT",
    from employee in employees
    where employee.Department == "IT"
    select employee);

PrintEmployees("Method syntax: Employees from IT",
    employees.Where(employee => employee.Department == "IT"));

PrintEmployees("Query syntax: Salary greater than 50000",
    from employee in employees
    where employee.Salary > 50000m
    select employee);

PrintEmployees("Method syntax: Salary greater than 50000",
    employees.Where(employee => employee.Salary > 50000m));

PrintEmployees("Query syntax: Ordered by salary descending",
    from employee in employees
    orderby employee.Salary descending
    select employee);

PrintEmployees("Method syntax: Ordered by salary descending",
    employees.OrderByDescending(employee => employee.Salary));

PrintLines("Query syntax: Employee names only",
    from employee in employees
    select employee.Name);

PrintLines("Method syntax: Employee names only",
    employees.Select(employee => employee.Name));

PrintEmployees("Query syntax: HR ordered by name",
    from employee in employees
    where employee.Department == "HR"
    orderby employee.Name
    select employee);

PrintEmployees("Method syntax: HR ordered by name",
    employees.Where(employee => employee.Department == "HR").OrderBy(employee => employee.Name));

Console.WriteLine();
Console.WriteLine("Method syntax is more common in modern C#, especially for chained queries.");
Console.WriteLine("Recommendation: beginners should learn both, then use the style that is clearest for the query.");

static void PrintEmployees(string title, IEnumerable<Employee> employees)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
    foreach (Employee employee in employees)
    {
        Console.WriteLine($"{employee.Id}: {employee.Name,-6} {employee.Department,-8} {employee.Salary:C}");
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

record Employee(int Id, string Name, string Department, decimal Salary);

List<Student> students = new()
{
    new(1, "Maria", "Lopez", 19, 8.5),
    new(2, "James", "Smith", 21, 7.8),
    new(3, "Ana", "Garcia", 18, 9.2),
    new(4, "Liam", "Brown", 22, 6.9),
    new(5, "Sofia", "Martinez", 20, 8.1),
    new(6, "Noah", "Wilson", 19, 7.4),
    new(7, "Emma", "Davis", 23, 9.0),
    new(8, "Lucas", "Miller", 18, 6.7)
};

// Where filters data by deciding which items stay.
// Select projects data by changing each item into a new shape.

// Select creates a sequence that contains only full name strings.
PrintLines("Full names only", students.Select(student => $"{student.FirstName} {student.LastName}"));

// Select creates anonymous objects with only the properties needed for this report.
var nameAndGrades = students.Select(student => new
{
    FullName = $"{student.FirstName} {student.LastName}",
    student.Grade
});

Console.WriteLine();
Console.WriteLine("=== Anonymous objects with FullName and Grade ===");
foreach (var student in nameAndGrades)
{
    Console.WriteLine($"{student.FullName,-20} Grade: {student.Grade}");
}

// Select can transform text, such as converting names to uppercase.
PrintLines("Uppercase names", students.Select(student => $"{student.FirstName} {student.LastName}".ToUpper()));

// Select can build friendly display sentences.
PrintLines("Custom sentences", students.Select(student => $"{student.FirstName} scored {student.Grade}"));

// Select also has an overload that gives the zero-based index of each item.
PrintLines("Select with index", students.Select((student, index) => $"{index + 1}. {student.FirstName} {student.LastName}"));

Console.WriteLine();
Console.WriteLine("Recap: Where filters items. Select transforms each item into a new value or shape.");

static void PrintLines(string title, IEnumerable<string> lines)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
    foreach (string line in lines)
    {
        Console.WriteLine(line);
    }
}

record Student(int Id, string FirstName, string LastName, int Age, double Grade);

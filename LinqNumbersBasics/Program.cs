List<int> numbers = new() { 4, 12, 7, 19, 4, 2, 15, 8, 23, 15, 42, 10, 6, 31, 8, 1 };

PrintTitle("Original numbers");
PrintNumbers(numbers);

// Where keeps only the items that match a condition.
var evenNumbers = numbers.Where(number => number % 2 == 0);
PrintTitle("Even numbers");
PrintNumbers(evenNumbers);

// Where can also filter numbers using a comparison.
var numbersGreaterThanTen = numbers.Where(number => number > 10);
PrintTitle("Numbers greater than 10");
PrintNumbers(numbersGreaterThanTen);

// Select transforms each number into a new value.
var numberSquares = numbers.Select(number => number * number);
PrintTitle("Squares of all numbers");
PrintNumbers(numberSquares);

// OrderBy sorts from low to high.
var sortedAscending = numbers.OrderBy(number => number);
PrintTitle("Numbers sorted ascending");
PrintNumbers(sortedAscending);

// OrderByDescending sorts from high to low.
var sortedDescending = numbers.OrderByDescending(number => number);
PrintTitle("Numbers sorted descending");
PrintNumbers(sortedDescending);

// Distinct removes duplicate values. OrderBy then sorts the unique values.
var distinctSortedValues = numbers.Distinct().OrderBy(number => number);
PrintTitle("Distinct values sorted ascending");
PrintNumbers(distinctSortedValues);

// Take returns only the first items from a sequence.
var topFiveHighestNumbers = numbers.OrderByDescending(number => number).Take(5);
PrintTitle("Top 5 highest numbers");
PrintNumbers(topFiveHighestNumbers);

// Skip ignores the first items and returns the rest.
var allExceptFirstThree = numbers.Skip(3);
PrintTitle("All numbers except the first 3");
PrintNumbers(allExceptFirstThree);

PrintTitle("Summary");
Console.WriteLine("LINQ means Language Integrated Query. It lets you filter, sort, transform, and summarize data using readable C# code.");
Console.WriteLine("LINQ is useful because the same style works with lists, arrays, databases, files, and many other data sources.");

static void PrintTitle(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}

static void PrintNumbers(IEnumerable<int> values)
{
    Console.WriteLine(string.Join(", ", values));
}

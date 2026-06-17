List<Course> courses = new()
{
    new(1, "C# Fundamentals", "Development", 4.8, 3200, 49m, true),
    new(2, "Advanced LINQ", "Development", 4.7, 1800, 79m, true),
    new(3, "Public Speaking", "Business", 4.3, 750, 35m, true),
    new(4, "Intro to SQL", "Development", 4.6, 2600, 0m, true),
    new(5, "UX Basics", "Design", 4.4, 900, 29m, true),
    new(6, "Cloud Starter", "IT", 4.9, 2100, 99m, true),
    new(7, "Draft Course", "Business", 3.8, 120, 19m, false),
    new(8, "Testing C#", "Development", 4.5, 1100, 59m, true),
    new(9, "Data Visualization", "Data", 4.2, 650, 45m, true),
    new(10, "Python for Data", "Data", 4.8, 3000, 0m, true),
    new(11, "Logo Design", "Design", 4.1, 400, 25m, false),
    new(12, "Web API Projects", "Development", 4.9, 2400, 89m, true)
};

// Where filters to published courses, OrderByDescending sorts by rating, and Take keeps the top 3.
PrintCourses("Top 3 highest-rated published courses",
    courses.Where(course => course.IsPublished).OrderByDescending(course => course.Rating).Take(3));

// Where filters by category, and Select transforms each course into only its title.
PrintLines("All course titles in the Development category",
    courses.Where(course => course.Category == "Development").Select(course => course.Title));

// Where filters published courses, and Average summarizes their ratings.
double averagePublishedRating = courses.Where(course => course.IsPublished).Average(course => course.Rating);
Console.WriteLine();
Console.WriteLine($"Average rating of published courses: {averagePublishedRating:F2}");

// Where filters free courses, and Count returns how many there are.
int freeCourseCount = courses.Where(course => course.Price == 0m).Count();
Console.WriteLine($"Number of free courses: {freeCourseCount}");

PrintCourses("Paid courses ordered by price",
    courses.Where(course => course.Price > 0m).OrderBy(course => course.Price));

PrintCourses("Courses with more than 1000 students",
    courses.Where(course => course.StudentsCount > 1000).OrderByDescending(course => course.StudentsCount));

Console.WriteLine();
Console.WriteLine("Chained LINQ queries read like a pipeline: start with data, filter it, sort it, transform it, and finally display or summarize it.");

static void PrintCourses(string title, IEnumerable<Course> courses)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
    foreach (Course course in courses)
    {
        Console.WriteLine($"{course.Title,-18} {course.Category,-12} Rating: {course.Rating:F1} Students: {course.StudentsCount,5} Price: {course.Price:C}");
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

record Course(int Id, string Title, string Category, double Rating, int StudentsCount, decimal Price, bool IsPublished);

List<Course> courses = new()
{
    new(1, "C# Fundamentals", 6, true),
    new(2, "Intro to LINQ", 3, true),
    new(3, "SQL Basics", 4, true),
    new(4, "Web APIs", 8, true),
    new(5, "Git Essentials", 2, true),
    new(6, "Testing Basics", 5, false),
    new(7, "Debugging C#", 3, true),
    new(8, "Async Programming", 7, false)
};

// Any checks whether at least one item matches the condition.
bool hasUnpublishedCourses = courses.Any(course => !course.IsPublished);
Console.WriteLine($"Are there any unpublished courses? {hasUnpublishedCourses}");

// All checks whether every item matches the condition.
bool allLongerThanTwoHours = courses.All(course => course.DurationHours > 2);
Console.WriteLine($"Are all courses longer than 2 hours? {allLongerThanTwoHours}");

// Select gets the titles, and Contains checks whether the specific title exists.
bool containsLinqTitle = courses.Select(course => course.Title).Contains("Intro to LINQ");
Console.WriteLine($"Does the collection contain the title 'Intro to LINQ'? {containsLinqTitle}");

// Select gets the IDs, and Contains checks whether the specific ID exists.
bool containsCourseIdSeven = courses.Select(course => course.Id).Contains(7);
Console.WriteLine($"Does the collection contain course ID 7? {containsCourseIdSeven}");

Console.WriteLine();
Console.WriteLine("Any = at least one item matches.");
Console.WriteLine("All = every item matches.");
Console.WriteLine("Contains = a specific item or value exists.");

record Course(int Id, string Title, int DurationHours, bool IsPublished);

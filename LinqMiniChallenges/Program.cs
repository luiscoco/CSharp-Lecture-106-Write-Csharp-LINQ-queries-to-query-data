List<Movie> movies = new()
{
    new(1, "Sky Run", "Action", 2018, 7.4),
    new(2, "Quiet Lake", "Drama", 2012, 8.1),
    new(3, "Code Red", "Action", 2020, 6.9),
    new(4, "Future City", "Sci-Fi", 2022, 8.6),
    new(5, "Laugh Track", "Comedy", 2016, 6.2),
    new(6, "Old Roads", "Drama", 2005, 7.8),
    new(7, "Moon Base", "Sci-Fi", 2019, 5.9),
    new(8, "Fast Exit", "Action", 2014, 4.8),
    new(9, "Family Dinner", "Comedy", 2021, 7.0),
    new(10, "Deep Signal", "Sci-Fi", 2017, 8.3),
    new(11, "The Trial", "Drama", 2023, 8.7),
    new(12, "Street Chase", "Action", 2024, 7.9)
};

// 1. Where filters movies released after 2015.
PrintMovies("Challenge 1: Movies released after 2015", movies.Where(movie => movie.Year > 2015));

// 2. Select projects each movie into only its title.
PrintLines("Challenge 2: Movie titles only", movies.Select(movie => movie.Title));

// 3. OrderByDescending sorts highest ratings first.
PrintMovies("Challenge 3: Movies sorted by rating descending", movies.OrderByDescending(movie => movie.Rating));

// 4. OrderByDescending plus First gets the highest-rated movie.
Console.WriteLine();
Console.WriteLine("=== Challenge 4: Highest-rated movie ===");
PrintMovie(movies.OrderByDescending(movie => movie.Rating).First());

// 5. GroupBy counts movies in each genre.
Console.WriteLine();
Console.WriteLine("=== Challenge 5: Count movies by genre ===");
foreach (var genreGroup in movies.GroupBy(movie => movie.Genre).OrderBy(group => group.Key))
{
    Console.WriteLine($"{genreGroup.Key}: {genreGroup.Count()}");
}

// 6. Any checks whether at least one movie has a low rating.
Console.WriteLine();
Console.WriteLine($"Challenge 6: Any movie below rating 5? {movies.Any(movie => movie.Rating < 5)}");

// 7. All checks whether every movie was released after 2000.
Console.WriteLine($"Challenge 7: Were all movies released after 2000? {movies.All(movie => movie.Year > 2000)}");

// 8. First gets the first Action movie in the list.
Console.WriteLine();
Console.WriteLine("=== Challenge 8: First movie in the Action genre ===");
PrintMovie(movies.First(movie => movie.Genre == "Action"));

static void PrintMovies(string title, IEnumerable<Movie> movies)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
    foreach (Movie movie in movies)
    {
        PrintMovie(movie);
    }
}

static void PrintMovie(Movie movie)
{
    Console.WriteLine($"{movie.Title,-15} {movie.Genre,-8} {movie.Year} Rating: {movie.Rating:F1}");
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

record Movie(int Id, string Title, string Genre, int Year, double Rating);

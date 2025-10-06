namespace SimpleMovieApp.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Director { get; set; }
    public int? Year { get; set; }
    public decimal? Rating { get; set; }
    public string? Overview { get; set; }
    public string? PosterUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class MovieSearchResult
{
    public List<Movie> Results { get; set; } = new();
    public int TotalResults { get; set; }
}
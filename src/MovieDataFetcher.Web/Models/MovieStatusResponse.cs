namespace MovieDataFetcher.Web.Models;

public class MovieStatusResponse
{
    public int MovieId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Director { get; set; }
    public int? Year { get; set; }
    public decimal? Rating { get; set; }
    public bool HasPoster { get; set; }
    public bool IsComplete { get; set; }
}


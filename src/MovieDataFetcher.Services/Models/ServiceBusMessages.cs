namespace MovieDataFetcher.Services.Models;

public class MovieMetadataMessage
{
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
}

public class MoviePosterMessage
{
    public int MovieId { get; set; }
    public string PosterPath { get; set; } = string.Empty;
}
